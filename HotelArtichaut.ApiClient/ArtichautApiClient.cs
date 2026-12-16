using System.Net.Http.Headers;
using System.Net.Http.Json;
using HotelArtichaut.ApiClient.Models;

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
}