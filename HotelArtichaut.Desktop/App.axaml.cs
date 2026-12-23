using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HotelArtichaut.ApiClient;
using HotelArtichaut.Desktop.ViewModels;
using HotelArtichaut.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HotelArtichaut.Desktop;

/// <summary>
/// Point de départ de l'application : prépare les services et ouvre la fenêtre principale.
/// </summary>
public partial class App : Application
{
    // Adresse utilisée si la variable d'environnement ARTICHAUT_API_URL n'est pas définie
    private const string DefaultApiUrl = "http://localhost:8081/";

    /// <inheritdoc />
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <inheritdoc />
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            IServiceProvider services = ConfigureServices();

            desktop.MainWindow = new MainWindow
            {
                DataContext = services.GetRequiredService<MainViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    // Déclare ce que le conteneur sait fabriquer
    private static IServiceProvider ConfigureServices()
    {
        ServiceCollection services = new ServiceCollection();

        // L'adresse dépend du poste : on la lit dans l'environnement plutôt que de l'écrire en dur.
        // Si elle est incorrecte, on n'enregistre pas de client : l'écran de connexion l'expliquera
        string apiUrl = Environment.GetEnvironmentVariable("ARTICHAUT_API_URL") ?? DefaultApiUrl;
        ArtichautApiClient? apiClient = ArtichautApiClientFactory.Create(apiUrl);
        if (apiClient is not null)
        {
            // Un seul client pour toute l'appli : il garde le token de connexion
            services.AddSingleton(apiClient);
        }

        services.AddSingleton<MainViewModel>();
        services.AddTransient<DashboardViewModel>();

        return services.BuildServiceProvider();
    }
}