using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Séjour à réserver.
/// </summary>
/// <param name="CheckInDate">Date d'arrivée.</param>
/// <param name="CheckOutDate">Date de départ.</param>
/// <param name="RoomIds">Identifiants des chambres à réserver.</param>
/// <param name="GuestCounts">Nombre de personnes pour chaque chambre de <paramref name="RoomIds"/>, dans le même ordre.</param>
public record BookingRequest(
    [property: JsonPropertyName("check_in_date")] DateOnly CheckInDate,
    [property: JsonPropertyName("check_out_date")] DateOnly CheckOutDate,
    [property: JsonPropertyName("room_id")] List<int> RoomIds,
    [property: JsonPropertyName("guest_count")] List<int> GuestCounts);
