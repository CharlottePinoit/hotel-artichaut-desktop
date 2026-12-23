using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Réponse de l'API après une réservation au nom d'un client sans compte.
/// </summary>
/// <param name="Booking">La réservation créée.</param>
public record GuestBookingResponse(
    [property: JsonPropertyName("bookingDTO")] BookingConfirmation Booking);
