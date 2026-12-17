using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

// Demande complète envoyée à l'API : le séjour et le client
public record GuestBookingRequest(
    [property: JsonPropertyName("bookingDTO")] BookingRequest Booking,
    [property: JsonPropertyName("guestRequest")] GuestRequest Guest);