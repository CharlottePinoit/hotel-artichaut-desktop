using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

// Réservation qui vient d'être créée. Le prix est calculé par l'API, en euros
public record BookingConfirmation(
    [property: JsonPropertyName("booking_id")] int BookingId,
    [property: JsonPropertyName("total_price")] decimal TotalPrice,
    [property: JsonPropertyName("booking_status")] string BookingStatus);