using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Demande complète envoyée à l'API pour réserver au nom d'un client sans compte.
/// </summary>
/// <param name="Booking">Le séjour à réserver.</param>
/// <param name="Guest">Le client.</param>
public record GuestBookingRequest(
    [property: JsonPropertyName("bookingDTO")] BookingRequest Booking,
    [property: JsonPropertyName("guestRequest")] GuestRequest Guest);
