using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

public record Facility(
    Dictionary<string, string> Name,
    [property: JsonPropertyName("icon_url")] string? IconUrl);