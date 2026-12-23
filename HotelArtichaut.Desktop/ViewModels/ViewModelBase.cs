using CommunityToolkit.Mvvm.ComponentModel;

namespace HotelArtichaut.Desktop.ViewModels;

/// <summary>
/// Classe mère de tous les ViewModels : fournit la notification de changement à la vue.
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    /// <summary>
    /// Appelée quand la page devient visible. Par défaut, ne fait rien.
    /// </summary>
    public virtual void OnNavigatedTo()
    {
    }
}