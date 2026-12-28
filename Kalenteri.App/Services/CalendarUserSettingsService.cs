
using System.IO;
using System.Text.Json;
using Kalenteri.App.Settings;

namespace Kalenteri.App.Services;

public sealed class CalendarUserSettingsService
{
    private readonly string _settingsFilePath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public CalendarUserSettingsService()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        var settingsDirectory = Path.Combine(appDataPath, "Vedessä", "Kalenteri");

        Directory.CreateDirectory(settingsDirectory);

        _settingsFilePath = Path.Combine(settingsDirectory, "settings.json");
    }

    public CalendarUserSettings Load()
    {
        if (!File.Exists(_settingsFilePath))
            return new CalendarUserSettings();

        try
        {
            var json = File.ReadAllText(_settingsFilePath);

            return JsonSerializer.Deserialize<CalendarUserSettings>(json, JsonOptions) ?? new CalendarUserSettings();
        }
        catch (JsonException)
        {
            return new CalendarUserSettings();
        }
        catch (IOException)
        {
            return new CalendarUserSettings();
        }
        catch (UnauthorizedAccessException)
        {
            return new CalendarUserSettings();
        }
    }

    public void Save(CalendarUserSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, JsonOptions);

        File.WriteAllText(_settingsFilePath, json);
    }
}
