using CommunityToolkit.Mvvm.ComponentModel;

namespace HotelArtichaut.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // La page affichée dans la fenêtre. Au démarrage : l'écran de connexion.
    // Type ViewModelBase : n'importe quel écran pourra être mis ici plus tard.
    [ObservableProperty]
    private ViewModelBase _currentPage = new LoginViewModel();
}