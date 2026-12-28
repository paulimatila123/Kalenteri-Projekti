
using System.Net;
using System.Text.Json;
using Kalenteri.Infrastructure.Timmi.DTOs;

namespace Kalenteri.Infrastructure.Timmi;

public sealed class TimmiClient : IDisposable
{
    private const string BaseUrl = "https://timmi.ouka.fi/WebTimmi/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly CookieContainer _cookieContainer = new();
    private readonly HttpClient _httpClient;
    private readonly SemaphoreSlim _requestLock = new(1, 1);

    private DateTime? _currentWeekStart;
    private int[] _currentDaysSelected = [1, 1, 0, 0, 0, 0, 0];

    private bool _sessionInitialized;
    private bool _disposed;

    public TimmiClient()
    {
        var handler = new HttpClientHandler
        {
            CookieContainer = _cookieContainer,
            AllowAutoRedirect = true
        };

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(60)
        };

        _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json, text/javascript, */*; q=0.01");

        _httpClient.DefaultRequestHeaders.Add("X-Requested-With", "XMLHttpRequest");

        _httpClient.DefaultRequestHeaders.Referrer = new Uri("https://timmi.ouka.fi/WebTimmi/menuAction.do?logicalForward=weekView");
    }

    public async Task InitializeSessionAsync(CancellationToken cancellationToken = default)
    {
        await _requestLock.WaitAsync(cancellationToken);

        try
        {
            ThrowIfDisposed();
            await InitializeSessionInternalAsync(cancellationToken);
        }
        finally
        {
            _requestLock.Release();
        }
    }

    public async Task UpdateCalendarDataAsync(DateTime weekStart, CancellationToken cancellationToken = default)
    {
        await _requestLock.WaitAsync(cancellationToken);

        try
        {
            ThrowIfDisposed();

            var monday = weekStart.Date;

            await EnsureSessionInitializedAsync(cancellationToken);

            var daysSelected = CreateDaysSelected(0, 2);

            await ExecuteWithSessionRecoveryAsync(
                async () =>
                {
                    await UpdateCalendarDataInternalAsync(
                        monday,
                        daysSelected,
                        cancellationToken);
                },
                cancellationToken);

            _currentWeekStart = monday;
        }
        finally
        {
            _requestLock.Release();
        }
    }

    public async Task<IReadOnlyList<TimmiEpisodeDto>> GetEpisodesAsync(CancellationToken cancellationToken = default)
    {
        await _requestLock.WaitAsync(cancellationToken);

        try
        {
            ThrowIfDisposed();

            if (_currentWeekStart is null)
            {
                throw new InvalidOperationException("Kalenteriviikko pitää asettaa ennen tapahtumien hakemista.");
            }

            return await ExecuteWithSessionRecoveryAsync(
                async () =>
                {
                    await UpdateCalendarDataInternalAsync(_currentWeekStart.Value, _currentDaysSelected, cancellationToken);

                    return await GetEpisodesInternalAsync(cancellationToken);
                },
                cancellationToken);
        }
        finally
        {
            _requestLock.Release();
        }
    }

    public async Task<IReadOnlyList<TimmiEpisodeDto>> GetEpisodesForWeekAsync(DateTime weekStart, CancellationToken cancellationToken = default)
    {
        await _requestLock.WaitAsync(cancellationToken);

        try
        {
            ThrowIfDisposed();

            var monday = weekStart.Date;

            await EnsureSessionInitializedAsync(cancellationToken);

            var allEpisodes = new List<TimmiEpisodeDto>();

            // Haetaan viikko kahden päivän erissä.
            // Viimeiseen erään jää sunnuntai.
            for (var firstDay = 0; firstDay < 7; firstDay += 2)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var dayCount = Math.Min(2, 7 - firstDay);
                var daysSelected = CreateDaysSelected(firstDay, dayCount);

                var episodes = await ExecuteWithSessionRecoveryAsync(
                    async () =>
                    {
                        await UpdateCalendarDataInternalAsync(monday, daysSelected, cancellationToken);

                        return await GetEpisodesInternalAsync(cancellationToken);
                    },
                    cancellationToken);

                allEpisodes.AddRange(episodes);
            }

            _currentWeekStart = monday;

            return allEpisodes;
        }
        finally
        {
            _requestLock.Release();
        }
    }

    private async Task EnsureSessionInitializedAsync(CancellationToken cancellationToken)
    {
        if (!_sessionInitialized)
        {
            await InitializeSessionInternalAsync(cancellationToken);
        }
    }

    private async Task InitializeSessionInternalAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("login.do?adminAreaId=73&loginName=GUEST&password=GUEST&uInterfaceVersion=21", cancellationToken);

        response.EnsureSuccessStatusCode();

        using var calendarResponse = await _httpClient.GetAsync("menuAction.do?logicalForward=weekView", cancellationToken);

        calendarResponse.EnsureSuccessStatusCode();

        _sessionInitialized = true;
    }

    private async Task<T> ExecuteWithSessionRecoveryAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            await EnsureSessionInitializedAsync(cancellationToken);

            try
            {
                return await operation();
            }
            catch (TimmiSessionExpiredException) when (attempt == 0)
            {
                _sessionInitialized = false;

                await InitializeSessionInternalAsync(cancellationToken);
            }
        }

        throw new InvalidOperationException("Timmin istunnon palauttaminen epäonnistui.");
    }

    private async Task ExecuteWithSessionRecoveryAsync(Func<Task> operation, CancellationToken cancellationToken)
    {
        await ExecuteWithSessionRecoveryAsync(
            async () =>
            {
                await operation();
                return true;
            },
            cancellationToken);
    }

    private async Task UpdateCalendarDataInternalAsync(DateTime monday, int[] daysSelected, CancellationToken cancellationToken)
    {
        var referenceDateMills = new DateTimeOffset(DateTime.SpecifyKind(monday, DateTimeKind.Local)).ToUnixTimeMilliseconds();

        var structure = new
        {
            referenceDateMills,
            roomPartIds = TimmiResourceCatalog.PoolResources
                .Select(resource => int.Parse(resource.Id))
                .ToArray(),
            daysSelected,
            viewType = 0,
            viewStartTime = 0,
            viewEndTime = 79_200_000
        };

        var structureJson = JsonSerializer.Serialize(structure);
        var encodedStructure = Uri.EscapeDataString(structureJson);

        using var response = await _httpClient.GetAsync($"calendarAjax.do?actionCode=updateCalendarData&structure={encodedStructure}", cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (IsLoginPage(content))
        {
            _sessionInitialized = false;
            throw new TimmiSessionExpiredException();
        }

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(content);

        if (!document.RootElement.TryGetProperty("success", out var success) || success.GetInt32() != 1)
        {
            var errorMessage = "Timmin kalenterin päivittäminen epäonnistui.";

            if (document.RootElement.TryGetProperty(
                    "errors",
                    out var errors) &&
                errors.ValueKind == JsonValueKind.Array &&
                errors.GetArrayLength() > 0 &&
                errors[0].TryGetProperty(
                    "errorMessage",
                    out var message))
            {
                errorMessage = message.GetString() ?? errorMessage;
            }

            throw new InvalidOperationException(errorMessage);
        }

        _currentWeekStart = monday;
        _currentDaysSelected = daysSelected.ToArray();
    }

    private async Task<IReadOnlyList<TimmiEpisodeDto>> GetEpisodesInternalAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("calendarAjax.do?actionCode=getEpisodes", cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (IsLoginPage(content))
        {
            _sessionInitialized = false;
            throw new TimmiSessionExpiredException();
        }

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(content);

        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("Timmin tapahtumavastaus ei ollut odotettu JSON-taulukko.");
        }

        return JsonSerializer.Deserialize<List<TimmiEpisodeDto>>(content, JsonOptions) ?? throw new InvalidOperationException("Timmin tapahtumavastauksen deserialisointi epäonnistui.");
    }

    private static int[] CreateDaysSelected(
        int firstDay,
        int dayCount)
    {
        var daysSelected = new int[7];

        for (var i = firstDay; i < firstDay + dayCount; i++)
        {
            daysSelected[i] = 1;
        }

        return daysSelected;
    }

    private static bool IsLoginPage(string content)
    {
        return content.Contains("<html", StringComparison.OrdinalIgnoreCase) || content.Contains("<!DOCTYPE html", StringComparison.OrdinalIgnoreCase);
    }

    private sealed class TimmiSessionExpiredException : Exception
    {
        public TimmiSessionExpiredException()
            : base("Timmin istunto on vanhentunut.")
        {
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _httpClient.Dispose();
        _requestLock.Dispose();
    }
}
