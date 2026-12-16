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
        HttpResponseMessage response = await _httpClient.GetAsync("healthz");
        return response.IsSuccessStatusCode;
    }
}