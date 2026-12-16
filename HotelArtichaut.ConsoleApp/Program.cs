using HotelArtichaut.ApiClient;

namespace HotelArtichaut.ConsoleApp;

class Program
{
    static async Task Main(string[] args)
    {
        HttpClient httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("http://localhost:8081/");

        ArtichautApiClient apiClient = new ArtichautApiClient(httpClient);

        bool isReady = await apiClient.IsApiReadyAsync();
        Console.WriteLine($"API prête : {isReady}");
    }
}