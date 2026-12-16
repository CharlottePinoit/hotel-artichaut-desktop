namespace HotelArtichaut.ApiClient.Models;

public record AuthResponse(string AccessToken)
{
    // Évite d'afficher le token par accident (console, logs)
    public override string ToString()
    {
        return "AuthResponse : AccessToken = ***";
    }

}