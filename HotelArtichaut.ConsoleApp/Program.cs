using HotelArtichaut.ApiClient;
using HotelArtichaut.ApiClient.Models;
using System.Text;

namespace HotelArtichaut.ConsoleApp;

// Déroule les étapes du programme. À chaque étape, si ça échoue : un message, et on s'arrête (return)
class Program
{
    static async Task Main(string[] args)
    {
        // Affiche correctement les accents sur toutes les machines
        Console.OutputEncoding = Encoding.UTF8;
        
        // 1. Où est l'API ?
        // Adresse de l'API : propre à chaque poste, 8081 par défaut
        string defaultApiUrl = "http://localhost:8081/";
        string apiUrl = ConsoleInput.ReadOrAsk("ARTICHAUT_API_URL", $"Adresse de l'API (Entrée = {defaultApiUrl}) : ", false, defaultApiUrl);
        ArtichautApiClient? apiClient = ArtichautApiClientFactory.Create(apiUrl);
        if (apiClient is null)
        {
            Console.WriteLine($"Adresse incorrecte. Exemple : {defaultApiUrl}");
            return;
        }

        // 2. Est-ce qu'elle répond ?
        bool isReady = await apiClient.IsApiReadyAsync();
        if (!isReady)
        {
            Console.WriteLine($"L'API ne répond pas à l'adresse {apiUrl}");
            Console.WriteLine("Vérifie que le back tourne et que le port est le bon.");
            return;
        }

        Console.WriteLine("API prête");
        
        // 3. Qui se connecte ?
        string email = ConsoleInput.ReadOrAsk("ARTICHAUT_EMAIL", "Email : ", false);
        string password = ConsoleInput.ReadOrAsk("ARTICHAUT_PASSWORD", "Mot de passe : ", true);

        // 4. L'API accepte-t-elle cette personne ?
        bool isLoggedIn = await apiClient.LoginAsync(email, password);
        
        if (!isLoggedIn)
        {
            Console.WriteLine("Connexion refusée : vérifie l'email et le mot de passe.");
            return;
        }

        Console.WriteLine("Connexion réussie");
        
        // 5. On récupère les réservations d'une période et on les affiche
        DateOnly start = ConsoleInput.AskDate("Réservations du");
        DateOnly end = ConsoleInput.AskDate("Réservations au");
        if (end < start)
        {
            Console.WriteLine("La date de fin doit être après la date de début, ou le même jour.");
            return;
        }
        List<Booking> bookings = await apiClient.GetBookingsAsync(start, end);

        BookingDisplay.Show(bookings);
        
        // 6. On récupère les chambres disponibles et on les affiche
        DateOnly checkIn = ConsoleInput.AskDate("Arrivée le");
        DateOnly checkOut = ConsoleInput.AskDate("Départ le");
        if (checkOut <= checkIn)
        {
            Console.WriteLine("La date de départ doit être après la date d'arrivée.");
            return;
        }
        int guestNumber = ConsoleInput.AskNumber("Nombre de personnes");
        List<AvailableRoom> rooms = await apiClient.GetAvailableRoomsAsync(checkIn, checkOut, guestNumber);

        Console.WriteLine($"Chambres disponibles du {checkIn} au {checkOut} :");
        RoomDisplay.Show(rooms);
        
        // 7. On réserve une des chambres affichées pour un client
        string roomNumber = ConsoleInput.AskText("Numéro de la chambre à réserver (ou non)");
        AvailableRoom? chosenRoom = rooms.FirstOrDefault(room => room.Number == roomNumber);
        if (chosenRoom is null)
        {
            Console.WriteLine("Aucune chambre choisie, rien n'a été réservé.");
            return;
        }

        GuestRequest guest = GuestForm.Ask();

        try
        {
            BookingConfirmation confirmation = await apiClient.BookRoomAsync(checkIn, checkOut, chosenRoom.RoomId, guestNumber, guest);
            Console.WriteLine($"Réservation {confirmation.BookingId} créée : {confirmation.TotalPrice:N2} €, statut {confirmation.BookingStatus}");
        }
        catch (BookingRefusedException refusal)
        {
            Console.WriteLine($"Réservation refusée : {refusal.Message}");
        }
    }
}
