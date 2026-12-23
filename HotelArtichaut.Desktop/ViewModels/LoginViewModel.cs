using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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
    // Message affiché sous les champs. null = pas de message.
    [ObservableProperty]
    private string? _errorMessage;

    // [RelayCommand] génère une commande publique "LoginCommand"
    // que le bouton de la vue pourra déclencher.
    [RelayCommand]
    private void Login()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Merci de saisir votre email et votre mot de passe.";
            return;
        }

        ErrorMessage = null;
    }
}