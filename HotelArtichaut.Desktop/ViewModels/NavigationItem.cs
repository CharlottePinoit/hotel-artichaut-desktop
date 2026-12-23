using System;

namespace HotelArtichaut.Desktop.ViewModels;

/// <summary>
/// Une entrée du menu de navigation.
/// </summary>
/// <param name="Title">Texte affiché dans le menu.</param>
/// <param name="CreateViewModel">Fonction qui crée la page quand on clique sur l'entrée.</param>
public record NavigationItem(string Title, Func<ViewModelBase> CreateViewModel);