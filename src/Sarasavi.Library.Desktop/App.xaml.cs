using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Sarasavi.Library.Desktop.ViewModels;
using Sarasavi.Library.Infrastructure;

namespace Sarasavi.Library.Desktop;

public partial class App : System.Windows.Application
{
    private ServiceProvider? provider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json", optional: false).Build();
            var configuredName = configuration["Database:FileName"] ?? "sarasavi-library.db";
            var databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SarasaviLibrary", configuredName);
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddLogging(x => x.AddDebug());
            services.AddLibraryInfrastructure(databasePath);
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<CatalogueViewModel>();
            services.AddTransient<BooksViewModel>();
            services.AddTransient<MembersViewModel>();
            services.AddTransient<LoansViewModel>();
            services.AddTransient<ReturnsViewModel>();
            services.AddTransient<ReservationsViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
            provider = services.BuildServiceProvider();
            await provider.MigrateDatabaseAsync();
            provider.GetRequiredService<MainWindow>().Show();
        }
        catch (Exception ex)
        {
            var logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SarasaviLibrary");
            Directory.CreateDirectory(logDirectory);
            File.AppendAllText(Path.Combine(logDirectory, "startup-error.log"), $"{DateTime.UtcNow:O} {ex}{Environment.NewLine}");
            MessageBox.Show($"Sarasavi Library could not start. {ex.Message}", "Startup error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        provider?.Dispose();
        base.OnExit(e);
    }
}
