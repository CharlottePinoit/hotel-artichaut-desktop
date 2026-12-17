using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

// Séjour à réserver. Pour chaque chambre de RoomIds, GuestCounts donne le nombre de personnes, dans le même ordre
public record BookingRequest(
    [property: JsonPropertyName("check_in_date")] DateOnly CheckInDate,
    [property: JsonPropertyName("check_out_date")] DateOnly CheckOutDate,
    [property: JsonPropertyName("room_id")] List<int> RoomIds,
    [property: JsonPropertyName("guest_count")] List<int> GuestCounts);