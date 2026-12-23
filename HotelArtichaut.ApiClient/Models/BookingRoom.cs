namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Chambre attachée à une réservation.
/// </summary>
/// <param name="RoomId">Identifiant de la chambre en base.</param>
/// <param name="RoomNumber">Numéro affiché de la chambre (ex. 102).</param>
/// <param name="RoomTypeId">Identifiant du type de chambre.</param>
/// <param name="RoomType">Nom du type de chambre.</param>
/// <param name="GuestCount">Nombre de personnes dans cette chambre.</param>
public record BookingRoom(
    int RoomId,
    string RoomNumber,
    int RoomTypeId,
    string RoomType,
    int GuestCount);
