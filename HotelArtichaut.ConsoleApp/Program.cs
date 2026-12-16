using HotelArtichaut.ApiClient;
using HotelArtichaut.ApiClient.Models;

namespace HotelArtichaut.ConsoleApp;

class Program
{
    static async Task Main(string[] args)
    {
        HttpClient httpClient = new HttpClient();
        // Adresse de l'API : propre à chaque poste, 8081 par défaut
        string apiUrl = Environment.GetEnvironmentVariable("ARTICHAUT_API_URL") ?? "http://localhost:8081/";
        httpClient.BaseAddress = new Uri(apiUrl);
        httpClient.Timeout = TimeSpan.FromSeconds(10);

        ArtichautApiClient apiClient = new ArtichautApiClient(httpClient);

        bool isReady = await apiClient.IsApiReadyAsync();
        Console.WriteLine($"API prête : {isReady}");
        
        string? email = Environment.GetEnvironmentVariable("ARTICHAUT_EMAIL");
        string? password = Environment.GetEnvironmentVariable("ARTICHAUT_PASSWORD");

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Identifiants manquants : vérifie les variables d'environnement.");
            return;
        }

        bool isLoggedIn = await apiClient.LoginAsync(email, password);
        Console.WriteLine($"Connexion réussie : {isLoggedIn}");
        
        List<Booking> bookings = await apiClient.GetBookingsAsync();

        foreach (Booking booking in bookings)
        {
            Console.WriteLine($"{booking.BookingId} : {booking.Firstname} {booking.Lastname}, du {booking.CheckInDate} au {booking.CheckOutDate}");
        }
    }
}