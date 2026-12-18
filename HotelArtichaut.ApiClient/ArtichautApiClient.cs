using System.Net.Http.Headers;
using System.Net.Http.Json;
using HotelArtichaut.ApiClient.Models;
using System.Net.Mail;
using System.Net;

namespace HotelArtichaut.ApiClient;

// Parle à l'API de l'hôtel : connexion, réservations, chambres disponibles et réservation d'une chambre.
// Le HttpClient est reçu de l'extérieur, ce qui permet de donner un faux client dans les tests
public class ArtichautApiClient
{
    private readonly HttpClient _httpClient;

    public ArtichautApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Vérifie que l'API répond. Renvoie false si elle est injoignable, sans planter
    public async Task<bool> IsApiReadyAsync()
    {
        try
        {
            HttpResponseMessage response = await _httpClient.GetAsync("healthz");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            // API injoignable : éteinte, mauvais port ou pas de réseau
            return false;
        }
        catch (TaskCanceledException)
        {
            // Délai dépassé : l'API n'a pas répondu à temps
            return false;
        }
    }

    // Se connecte avec un compte de l'API. Si ça marche, le token est ajouté à tous les appels suivants
    public async Task<bool> LoginAsync(string email, string password)
    {
        // 1. Vérifier les identifiants : sans email ou mot de passe, inutile d'appeler l'API
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        // 2. Exiger HTTPS : en HTTP, le mot de passe circulerait en clair sur le réseau.
        //    Exception : en local, rien ne sort de l'ordinateur
        Uri? address = _httpClient.BaseAddress;
        if (address is null || (address.Scheme != Uri.UriSchemeHttps && !address.IsLoopback))
        {
            throw new InvalidOperationException("L'adresse de l'API doit être en HTTPS.");
        }

        // 3. Envoyer l'email et le mot de passe
        LoginRequest request = new LoginRequest(email, password);
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("auth/login", request);

        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        // 4. Lire le token dans la réponse
        AuthResponse? authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        if (string.IsNullOrEmpty(authResponse?.AccessToken))
        {
            return false;
        }

        // 5. Ajouter le token à tous les appels suivants (en-tête Authorization: Bearer …)
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", authResponse.AccessToken);
        return true;
    }

    // Se déconnecte : les appels suivants partiront sans token
    public void Logout()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    // Toutes les réservations (réservé aux admins).
    // Attention : l'API n'envoie pas les réservations en attente de paiement
    public async Task<List<Booking>> GetBookingsAsync()
    {
        List<Booking>? bookings = await _httpClient.GetFromJsonAsync<List<Booking>>("admin/bookings");
        return bookings ?? [];
    }

    // Réservations des clients présents entre deux dates, même s'ils sont arrivés avant.
    // L'API ne sait pas filtrer par période : on filtre ici
    public async Task<List<Booking>> GetBookingsAsync(DateOnly start, DateOnly end)
    {
        // Période impossible : mieux vaut une erreur qu'une liste vide trompeuse
        if (end < start)
        {
            throw new ArgumentException("La date de fin doit être après la date de début, ou le même jour.");
        }

        List<Booking> allBookings = await GetBookingsAsync();

        // Présent pendant la période = arrivé au plus tard le dernier jour ET parti au plus tôt le premier
        return allBookings
            .Where(booking => booking.CheckInDate <= end && booking.CheckOutDate >= start)
            .ToList();
    }

    // Chambres libres entre deux dates, pour un nombre de personnes donné
    public async Task<List<AvailableRoom>> GetAvailableRoomsAsync(DateOnly checkIn, DateOnly checkOut, int guestNumber)
    {
        // 1. Vérifier les dates : un séjour dure au moins une nuit.
        //    Sinon l'API renvoie une liste vide, et on croirait l'hôtel complet
        if (checkOut <= checkIn)
        {
            throw new ArgumentException("La date de départ doit être après la date d'arrivée.");
        }

        // 2. Envoyer la recherche. En cas d'erreur de l'API, on la signale :
        //    une liste vide doit vouloir dire « aucune chambre libre », pas « l'API est en panne »
        RequestRoom request = new RequestRoom(checkIn, checkOut, guestNumber);
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("rooms/available", request);
        response.EnsureSuccessStatusCode();

        // 3. Lire la liste des chambres
        List<AvailableRoom>? rooms = await response.Content.ReadFromJsonAsync<List<AvailableRoom>>();
        return rooms ?? [];
    }

    // Réserve une chambre pour un client sans compte, et renvoie la confirmation.
    // BookingRefusedException : réservation refusée, avec un message à montrer à l'employé
    public async Task<BookingConfirmation> BookRoomAsync(DateOnly checkIn, DateOnly checkOut, int roomId, int guestNumber, GuestRequest guest)
    {
        // 1. Vérifier le client et le séjour, sans appeler l'API
        CheckGuest(guest);

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (checkIn < today)
        {
            throw new BookingRefusedException("La date d'arrivée est déjà passée.");
        }

        if (guestNumber < 1)
        {
            throw new BookingRefusedException("Il faut au moins une personne.");
        }

        // 2. Vérifier la chambre : elle a pu être prise entre-temps, et l'API ne le contrôle pas
        List<AvailableRoom> availableRooms = await GetAvailableRoomsAsync(checkIn, checkOut, guestNumber);
        AvailableRoom? room = availableRooms.FirstOrDefault(available => available.RoomId == roomId);
        if (room is null)
        {
            throw new BookingRefusedException("Cette chambre n'est plus disponible à ces dates.");
        }

        if (guestNumber > room.MaxCapacity)
        {
            throw new BookingRefusedException($"Cette chambre accueille {room.MaxCapacity} personnes maximum.");
        }

        // 3. Envoyer la demande : le séjour et le client.
        //    409 (Conflict) : l'email appartient à un client qui a déjà un compte
        BookingRequest booking = new BookingRequest(checkIn, checkOut, [roomId], [guestNumber]);
        GuestBookingRequest request = new GuestBookingRequest(booking, guest);

        using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("booking/guest", request);
        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new BookingRefusedException("Un compte client existe déjà avec cette adresse email.");
        }
        response.EnsureSuccessStatusCode();

        // 4. Lire la confirmation : sans elle, on ne peut pas affirmer que c'est réservé
        GuestBookingResponse? result = await response.Content.ReadFromJsonAsync<GuestBookingResponse>();
        if (result?.Booking is null)
        {
            throw new InvalidOperationException("L'API n'a pas renvoyé la réservation.");
        }

        return result.Booking;
    }

    // Vérifie les informations du client avant de réserver.
    // L'API ne les contrôle pas : sans ces règles, l'hôtel pourrait enregistrer un client impossible à contacter
    private static void CheckGuest(GuestRequest guest)
    {
        // 1. Tous les champs sont obligatoires
        string[] requiredFields =
        [
            guest.Lastname, guest.Firstname, guest.Email, guest.PhoneNumber,
            guest.Address.Street, guest.Address.PostalCode, guest.Address.City
        ];

        if (requiredFields.Any(string.IsNullOrWhiteSpace))
        {
            throw new BookingRefusedException("Toutes les informations du client sont obligatoires.");
        }

        // 2. Email au format nom@domaine.fr
        bool isValidEmail = MailAddress.TryCreate(guest.Email, out MailAddress? address)
                            && address.Address == guest.Email
                            && address.Host.Contains('.');
        if (!isValidEmail)
        {
            throw new BookingRefusedException("L'adresse email est incorrecte. Exemple : nom@domaine.fr");
        }

        // 3. Téléphone : règle souple pour accepter les numéros étrangers.
        //    20 caractères au plus : c'est la limite de la base de données
        string phone = guest.PhoneNumber;
        bool isValidPhone = phone.Length <= 20
                            && phone.Count(char.IsAsciiDigit) >= 6
                            && phone.All(character => char.IsAsciiDigit(character) || " +.-()".Contains(character));
        if (!isValidPhone)
        {
            throw new BookingRefusedException("Le numéro de téléphone est incorrect. Exemple : 06 12 34 56 78");
        }

        // 4. Pays : code de 2 lettres majuscules (FR, CH…), comme dans la base de données
        string country = guest.Address.Country;
        if (country.Length != 2 || !country.All(char.IsAsciiLetterUpper))
        {
            throw new BookingRefusedException("Le pays doit être un code de 2 lettres majuscules, par exemple FR.");
        }
    }
}