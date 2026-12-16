namespace HotelArtichaut.ApiClient.Models;

public record LoginRequest(string Email, string Password)
{
    // Évite d'afficher le mot de passe par accident (console, logs)
    public override string ToString()
    {
        return $"LoginRequest : Email = {Email}, Password = ***";
    }
}