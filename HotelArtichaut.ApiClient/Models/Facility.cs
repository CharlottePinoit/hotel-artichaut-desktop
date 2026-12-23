using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Équipement d'une chambre (Wi-Fi, climatisation…).
/// </summary>
/// <param name="Name">Nom traduit, par code de langue (fr, en…).</param>
/// <param name="IconUrl">Adresse de l'icône, si elle existe.</param>
public record Facility(
    Dictionary<string, string> Name,
    [property: JsonPropertyName("icon_url")] string? IconUrl);
