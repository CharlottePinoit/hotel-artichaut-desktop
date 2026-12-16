namespace HotelArtichaut.ApiClient.Models;

public record AuthResponse(string AccessToken)
{
    public override string ToString()
    {
        return "AuthResponse : AccessToken = ***";
    }

}