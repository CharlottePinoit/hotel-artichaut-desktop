using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotelArtichaut.ApiClient;
using Microsoft.Extensions.DependencyInjection;

namespace HotelArtichaut.Desktop.ViewModels;

/// <summary>
/// Cadre de l'application après connexion : bandeau, menu de navigation et page sélectionnée.
/// </summary>
public partial class ShellViewModel : ViewModelBase
{
    private readonly ArtichautApiClient _apiClient;
    private readonly Action _onLoggedOut;

    /// <summary>
    /// Crée le menu et affiche la première page.
    /// </summary>
    /// <param name="services">Conteneur de services, pour créer les pages.</param>
    /// <param name="onLoggedOut">Action lancée après la déconnexion.</param>
    public ShellViewModel(IServiceProvider services, Action onLoggedOut)
    {
        _apiClient = services.GetRequiredService<ArtichautApiClient>();
        _onLoggedOut = onLoggedOut;

        MenuItems = new List<NavigationItem>
        {
            new NavigationItem("Tableau de bord", () => services.GetRequiredService<DashboardViewModel>()),
            new NavigationItem("Arrivées", () => new ComingSoonViewModel("Arrivées")),
            new NavigationItem("Départs", () => new ComingSoonViewModel("Départs")),
            new NavigationItem("Réservations", () => new ComingSoonViewModel("Réservations")),
            new NavigationItem("Chambres", () => new ComingSoonViewModel("Chambres")),
            new NavigationItem("Nouvelle réservation", () => new ComingSoonViewModel("Nouvelle réservation"))
        };

        SelectedMenuItem = MenuItems[0];
    }

    /// <summary>Entrées du menu de gauche.</summary>
    public IReadOnlyList<NavigationItem> MenuItems { get; }

    /// <summary>Page affichée à droite du menu.</summary>
    [ObservableProperty]
    public partial ViewModelBase? CurrentPage { get; set; }

    /// <summary>Entrée du menu sélectionnée.</summary>
    [ObservableProperty]
    public partial NavigationItem? SelectedMenuItem { get; set; }

    // Méthode appelée automatiquement par le Toolkit quand SelectedMenuItem change
    partial void OnSelectedMenuItemChanged(NavigationItem? value)
    {
        if (value is null)
        {
            return;
        }

        CurrentPage = value.CreateViewModel();
        CurrentPage.OnNavigatedTo();
    }

    [RelayCommand]
    private void Logout()
    {
        _apiClient.Logout();
        _onLoggedOut();
    }
}