using System;
using CommunityToolkit.Mvvm.ComponentModel;
using HotelArtichaut.ApiClient;
using Microsoft.Extensions.DependencyInjection;

namespace HotelArtichaut.Desktop.ViewModels;

/// <summary>
/// ViewModel de la fenêtre : affiche l'écran de connexion, puis l'application une fois connecté.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IServiceProvider _services;

    /// <summary>
    /// Crée la fenêtre et affiche l'écran de connexion.
    /// </summary>
    /// <param name="services">Conteneur de services, fourni automatiquement.</param>
    public MainViewModel(IServiceProvider services)
    {
        _services = services;
        ShowLogin();
    }

    /// <summary>Écran affiché dans la fenêtre : connexion ou application.</summary>
    [ObservableProperty]
    public partial ViewModelBase? CurrentPage { get; set; }

    private void ShowLogin()
    {
        // GetService renvoie null si l'adresse de l'API était incorrecte au démarrage
        CurrentPage = new LoginViewModel(_services.GetService<ArtichautApiClient>(), ShowShell);
    }

    private void ShowShell()
    {
        CurrentPage = new ShellViewModel(_services, ShowLogin);
    }
}