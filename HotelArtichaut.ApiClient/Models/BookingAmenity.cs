namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Service additionnel réservé avec un séjour (petit-déjeuner, parking…).
/// </summary>
/// <param name="Name">Nom du service.</param>
/// <param name="Price">Prix du service, en euros.</param>
public record BookingAmenity(string Name, int Price);
