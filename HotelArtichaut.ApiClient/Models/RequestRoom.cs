namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Recherche de chambres disponibles envoyée à l'API.
/// </summary>
/// <param name="CheckIn">Date d'arrivée.</param>
/// <param name="CheckOut">Date de départ.</param>
/// <param name="GuestNumber">Nombre de personnes.</param>
public record RequestRoom(DateOnly CheckIn, DateOnly CheckOut, int GuestNumber);
