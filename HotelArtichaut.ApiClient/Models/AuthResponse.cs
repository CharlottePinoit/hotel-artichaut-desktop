namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Réponse de l'API à une connexion réussie.
/// </summary>
/// <param name="AccessToken">Token JWT à joindre à chaque appel suivant (en-tête Authorization).</param>
public record AuthResponse(string AccessToken)
{
    /// <summary>
    /// Masque le token pour éviter de l'afficher par accident (console, logs).
    /// </summary>
    /// <returns>Une description sans le token.</returns>
    public override string ToString()
    {
        return "AuthResponse : AccessToken = ***";
    }
}
