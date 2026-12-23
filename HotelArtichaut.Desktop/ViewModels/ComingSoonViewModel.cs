namespace HotelArtichaut.Desktop.ViewModels;

/// <summary>
/// Page provisoire pour les fonctionnalités pas encore développées.
/// </summary>
/// <param name="title">Nom de la fonctionnalité.</param>
public partial class ComingSoonViewModel(string title) : ViewModelBase
{
    /// <summary>Nom de la fonctionnalité affiché en titre.</summary>
    public string Title { get; } = title;
}