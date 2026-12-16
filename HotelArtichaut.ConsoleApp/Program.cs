using HotelArtichaut.ApiClient;
using HotelArtichaut.ApiClient.Models;
using System.Text;

namespace HotelArtichaut.ConsoleApp;

class Program
{
    static async Task Main(string[] args)
    {
        // Affiche correctement les accents sur toutes les machines
        Console.OutputEncoding = Encoding.UTF8;
        
        HttpClient httpClient = new HttpClient();
        // Adresse de l'API : propre à chaque poste, 8081 par défaut
        string apiUrl = ReadOrAsk("ARTICHAUT_API_URL", "Adresse de l'API (Entrée = http://localhost:8081/) : ", false);
        if (apiUrl == "")
        {
            apiUrl = "http://localhost:8081/";
        }
        bool isValidUrl = Uri.TryCreate(apiUrl, UriKind.Absolute, out Uri? apiUri)
                          && (apiUri.Scheme == "http" || apiUri.Scheme == "https");
        if (!isValidUrl)
        {
            Console.WriteLine("Adresse incorrecte. Exemple : http://localhost:8081/");
            return;
        }

        httpClient.BaseAddress = apiUri;
        httpClient.Timeout = TimeSpan.FromSeconds(10);

        ArtichautApiClient apiClient = new ArtichautApiClient(httpClient);

        bool isReady = await apiClient.IsApiReadyAsync();
        if (!isReady)
        {
            Console.WriteLine($"L'API ne répond pas à l'adresse {apiUrl}");
            Console.WriteLine("Vérifie que le back tourne et que le port est le bon.");
            return;
        }

        Console.WriteLine("API prête");
        
        string email = ReadOrAsk("ARTICHAUT_EMAIL", "Email : ", false);
        string password = ReadOrAsk("ARTICHAUT_PASSWORD", "Mot de passe : ", true);

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("L'email et le mot de passe sont obligatoires.");
            return;
        }

        bool isLoggedIn = await apiClient.LoginAsync(email, password);
        
        if (!isLoggedIn)
        {
            Console.WriteLine("Connexion refusée : vérifie l'email et le mot de passe.");
            return;
        }

        Console.WriteLine("Connexion réussie");
        
        List<Booking> bookings = await apiClient.GetBookingsAsync();

        foreach (Booking booking in bookings)
        {
            Console.WriteLine($"{booking.BookingId} : {booking.Firstname} {booking.Lastname}, du {booking.CheckInDate} au {booking.CheckOutDate}");
        }
    }
    // Lit une variable d'environnement, ou pose la question si elle n'existe pas
    static string ReadOrAsk(string variableName, string question, bool isSecret)
    {
        string? value = Environment.GetEnvironmentVariable(variableName);
        if (!string.IsNullOrEmpty(value))
        {
            return value;
        }

        Console.Write(question);
        if (isSecret)
        {
            return ReadHidden();
        }
        return Console.ReadLine() ?? "";
    }
    // Lit un texte sans l'afficher à l'écran
    static string ReadHidden()
    {
        string text = "";
        ConsoleKeyInfo key = Console.ReadKey(intercept: true);

        while (key.Key != ConsoleKey.Enter)
        {
            if (key.Key == ConsoleKey.Backspace)
            {
                // Touche Effacer : on enlève le dernier caractère, s'il y en a un
                if (text.Length > 0)
                {
                    text = text.Substring(0, text.Length - 1);
                }
            }
            else
            {
                text += key.KeyChar;
            }
            key = Console.ReadKey(intercept: true);
        }

        Console.WriteLine();
        return text;
    }
}