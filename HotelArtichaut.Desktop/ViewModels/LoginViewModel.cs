using CommunityToolkit.Mvvm.ComponentModel;

namespace HotelArtichaut.Desktop.ViewModels;

// "partial" : une partie de la classe est écrite par toi,
// l'autre est générée automatiquement par le CommunityToolkit à la compilation.
public partial class LoginViewModel : ViewModelBase
{
    // [ObservableProperty] transforme ce champ privé en propriété publique "Email"
    // qui prévient la vue à chaque changement (INotifyPropertyChanged).
    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;
}