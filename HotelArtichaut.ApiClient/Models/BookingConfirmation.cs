using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Réservation qui vient d'être créée.
/// </summary>
/// <param name="BookingId">Numéro de la nouvelle réservation.</param>
/// <param name="TotalPrice">Prix total calculé par l'API, en euros.</param>
/// <param name="BookingStatus">Statut de la réservation à sa création.</param>
public record BookingConfirmation(
    [property: JsonPropertyName("booking_id")] int BookingId,
    [property: JsonPropertyName("total_price")] decimal TotalPrice,
    [property: JsonPropertyName("booking_status")] string BookingStatus);
