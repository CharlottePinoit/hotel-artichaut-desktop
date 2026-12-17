using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

// Réponse de l'API après une réservation
public record GuestBookingResponse(
    [property: JsonPropertyName("bookingDTO")] BookingConfirmation Booking);