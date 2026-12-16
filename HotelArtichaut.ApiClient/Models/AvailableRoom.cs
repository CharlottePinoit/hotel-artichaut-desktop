using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

public record AvailableRoom(
    int RoomId,
    string Number,
    int Floor,
    int RoomTypeId,
    int MaxCapacity,
    [property: JsonPropertyName("base_rate")] int BaseRate,
    string? Image,
    string Name,
    Dictionary<string, string> Description,
    List<Facility>? Facilities);