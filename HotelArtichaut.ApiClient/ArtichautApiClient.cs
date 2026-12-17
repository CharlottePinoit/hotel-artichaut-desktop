using System.Net.Http.Headers;
using System.Net.Http.Json;
using HotelArtichaut.ApiClient.Models;
using System.Net.Mail;
using System.Net;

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
    public async Task<bool> LoginAsync(string email, string password)
    {
        // Sans email ou sans mot de passe, inutile d'appeler l'API
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return false;
        }
        // 1.On exige HTTPS : en HTTP, le mot de passe circulerait en clair (lisible) sur le réseau
        // Exception : en local, rien ne sort de l'ordinateur
        Uri? address = _httpClient.BaseAddress;
        if (address is null || (address.Scheme != Uri.UriSchemeHttps && !address.IsLoopback))
        {
            throw new InvalidOperationException("L'adresse de l'API doit être en HTTPS.");
        }
        // 2. On montre son email et son mot de passe
        LoginRequest request = new LoginRequest(email, password);
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("auth/login", request);

        // 3. Connexion refusée : on s'arrête là
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        // 4. On lit le badge (le token) dans la réponse
        AuthResponse? authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        if (string.IsNullOrEmpty(authResponse?.AccessToken))
        {
            return false;
        }

        // 5. On accroche le badge : il sera présenté à chaque prochain appel
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", authResponse.AccessToken);
        return true;
    }
    
    public void Logout()
    {
        // On décroche le badge : les prochains appels partiront sans token
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
    
    public async Task<List<Booking>> GetBookingsAsync()
    {
        List<Booking>? bookings = await _httpClient.GetFromJsonAsync<List<Booking>>("admin/bookings");
        return bookings ?? [];
    }
    // Réservations des clients présents entre deux dates, même s'ils sont arrivés avant
    public async Task<List<Booking>> GetBookingsAsync(DateOnly start, DateOnly end)
    {
        // Période impossible : mieux vaut une erreur qu'une liste vide trompeuse
        if (end < start)
        {
            throw new ArgumentException("La date de fin doit être après la date de début, ou le même jour.");
        }
        List<Booking> allBookings = await GetBookingsAsync();

        // Where garde seulement les réservations qui respectent la condition (comme filter en JavaScript)
        return allBookings
            .Where(booking => booking.CheckInDate <= end && booking.CheckOutDate >= start)
            .ToList();
    }
    // Chambres libres entre deux dates, pour un nombre de personnes donné
    public async Task<List<AvailableRoom>> GetAvailableRoomsAsync(DateOnly checkIn, DateOnly checkOut, int guestNumber)
    {
        // Un séjour dure au moins une nuit. Sinon l'API renvoie une liste vide, et on croirait l'hôtel complet
        if (checkOut <= checkIn)
        {
            throw new ArgumentException("La date de départ doit être après la date d'arrivée.");
        }
        
        // 1. On remplit la question et on l'envoie
        RequestRoom request = new RequestRoom(checkIn, checkOut, guestNumber);
        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("rooms/available", request);

        // 2. Si l'API répond par une erreur, on la signale
        response.EnsureSuccessStatusCode();

        // 3. On lit la liste des chambres (liste vide s'il n'y a rien)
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

        // 3. Envoyer la demande : le séjour et le client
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
    // Vérifie les infos du client avec les mêmes règles que le formulaire du site
    private static void CheckGuest(GuestRequest guest)
    {
        string[] requiredFields =
        [
            guest.Lastname, guest.Firstname, guest.Email, guest.PhoneNumber,
            guest.Address.Street, guest.Address.PostalCode, guest.Address.City
        ];

        // Any : est-ce qu'au moins un des champs est vide ?
        if (requiredFields.Any(string.IsNullOrWhiteSpace))
        {
            throw new BookingRefusedException("Toutes les informations du client sont obligatoires.");
        }

        // Format nom@domaine.fr : TryCreate vérifie la structure, et on exige un point dans le domaine
        bool isValidEmail = MailAddress.TryCreate(guest.Email, out MailAddress? address)
                            && address.Address == guest.Email
                            && address.Host.Contains('.');
        if (!isValidEmail)
        {
            throw new BookingRefusedException("L'adresse email est incorrecte. Exemple : nom@domaine.fr");
        }
        // Règle souple pour accepter les numéros étrangers. 20 caractères : limite de la base de données
        string phone = guest.PhoneNumber;
        bool isValidPhone = phone.Length <= 20
                            && phone.Count(char.IsAsciiDigit) >= 6
                            && phone.All(character => char.IsAsciiDigit(character) || " +.-()".Contains(character));
        if (!isValidPhone)
        {
            throw new BookingRefusedException("Le numéro de téléphone est incorrect. Exemple : 06 12 34 56 78");
        }

        // Length : nombre de lettres. All : est-ce que toutes sont des majuscules de A à Z ?
        string country = guest.Address.Country;
        if (country.Length != 2 || !country.All(char.IsAsciiLetterUpper))
        {
            throw new BookingRefusedException("Le pays doit être un code de 2 lettres majuscules, par exemple FR.");
        }
    }
}