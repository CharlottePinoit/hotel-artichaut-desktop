using System;
using System.Net.Http;
using System.Net.Mail;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotelArtichaut.ApiClient;

namespace HotelArtichaut.Desktop.ViewModels;

/// <summary>
/// Écran de connexion : vérifie la saisie de l'employé, puis le connecte à l'API de l'hôtel.
/// </summary>
public partial class LoginViewModel : ViewModelBase
{
    private readonly ArtichautApiClient? _apiClient;
    private readonly Action _onLoggedIn;

    /// <summary>
    /// Crée l'écran de connexion.
    /// </summary>
    /// <param name="apiClient">Client de l'API, ou null si l'adresse de l'API est incorrecte.</param>
    /// <param name="onLoggedIn">Action lancée après une connexion réussie.</param>
    public LoginViewModel(ArtichautApiClient? apiClient, Action onLoggedIn)
    {
        _apiClient = apiClient;
        _onLoggedIn = onLoggedIn;
    }

    /// <summary>Email saisi par l'employé.</summary>
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    /// <summary>Mot de passe saisi par l'employé. Vidé après chaque tentative.</summary>
    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    /// <summary>Message d'erreur affiché sous les champs, ou null s'il n'y a pas d'erreur.</summary>
    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    // Génère LoginCommand. Pendant la connexion, la commande est désactivée (pas de double envoi)
    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = null;

        // 1. Vérifier la saisie avant d'appeler l'API
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Merci de saisir votre email et votre mot de passe.";
            return;
        }

        string email = Email.Trim();
        if (!MailAddress.TryCreate(email, out _))
        {
            ErrorMessage = "L'adresse email est incorrecte. Exemple : nom@domaine.fr";
            return;
        }

        if (_apiClient is null)
        {
            ErrorMessage = "Adresse de l'API incorrecte : vérifiez la variable ARTICHAUT_API_URL.";
            return;
        }

        // 2. Appeler l'API, sans jamais laisser une panne réseau faire planter l'appli
        try
        {
            bool isLoggedIn = await _apiClient.LoginAsync(email, Password);
            if (!isLoggedIn)
            {
                // Message volontairement vague : on ne révèle pas lequel des deux est faux
                ErrorMessage = "Email ou mot de passe incorrect.";
                return;
            }
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Serveur injoignable : vérifiez la connexion puis réessayez.";
            return;
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Le serveur ne répond pas : réessayez dans un instant.";
            return;
        }
        catch (InvalidOperationException exception)
        {
            // Levée par la librairie si l'adresse de l'API n'est pas en HTTPS
            ErrorMessage = exception.Message;
            return;
        }
        finally
        {
            // Le mot de passe ne reste pas en mémoire dans l'écran
            Password = string.Empty;
        }

        _onLoggedIn();
    }
}