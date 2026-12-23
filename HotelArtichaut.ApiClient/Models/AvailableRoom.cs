using System.Text.Json.Serialization;

namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Chambre libre renvoyée par la recherche de disponibilités.
/// </summary>
/// <param name="RoomId">Identifiant de la chambre en base.</param>
/// <param name="Number">Numéro affiché de la chambre (ex. 102).</param>
/// <param name="Floor">Étage.</param>
/// <param name="RoomTypeId">Identifiant du type de chambre.</param>
/// <param name="MaxCapacity">Nombre maximal de personnes.</param>
/// <param name="BaseRate">Prix de base par nuit, en euros.</param>
/// <param name="Image">Adresse de la photo du type de chambre, si elle existe.</param>
/// <param name="Name">Nom du type de chambre.</param>
/// <param name="Description">Description traduite, par code de langue (fr, en…).</param>
/// <param name="Facilities">Équipements de la chambre, si l'API les envoie.</param>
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
