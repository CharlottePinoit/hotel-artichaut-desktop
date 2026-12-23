namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Identifiants envoyés à l'API pour se connecter.
/// </summary>
/// <param name="Email">Email du compte.</param>
/// <param name="Password">Mot de passe du compte.</param>
public record LoginRequest(string Email, string Password)
{
    /// <summary>
    /// Masque le mot de passe pour éviter de l'afficher par accident (console, logs).
    /// </summary>
    /// <returns>Une description sans le mot de passe.</returns>
    public override string ToString()
    {
        return $"LoginRequest : Email = {Email}, Password = ***";
    }
}
