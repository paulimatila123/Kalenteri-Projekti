
using System.Windows;
using Kalenteri.App.ViewModels;
using Kalenteri.Application.Interfaces;
using Kalenteri.Application.Services;
using Kalenteri.Application.Classifiers;
using Kalenteri.Infrastructure.Timmi;
using Kalenteri.App.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Kalenteri.App;

public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Timmi-integraatio
        services.AddSingleton<TimmiClient>();
        services.AddSingleton<TimmiEpisodeMapper>();
        services.AddSingleton<IReservationProvider, TimmiReservationProvider>();

        services.AddSingleton<IReservationClassifier, ReservationClassifier>();

        services.AddSingleton<CalendarDataService>();
        services.AddSingleton<CalendarWeekService>();

        services.AddSingleton<CalendarUserSettingsService>();

        services.AddSingleton<MainWindow>();
        services.AddSingleton<CalendarViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();

        base.OnExit(e);
    }
}
