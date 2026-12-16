namespace HotelArtichaut.ApiClient;

public class ArtichautApiClient
{
    private readonly HttpClient _httpClient;

    public ArtichautApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> IsApiReadyAsync()
    {
        try
        {
            HttpResponseMessage response = await _httpClient.GetAsync("healthz");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            // API injoignable : éteinte, ou pas de réseau
            return false;
        }
        catch (TaskCanceledException)
        {
            // Délai dépassé : l'API n'a pas répondu à temps
            return false;
        }
    }
}