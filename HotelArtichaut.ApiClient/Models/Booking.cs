namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Réservation telle que renvoyée par la liste des réservations (réservée aux admins).
/// </summary>
/// <param name="BookingId">Numéro de la réservation.</param>
/// <param name="Firstname">Prénom du client.</param>
/// <param name="Lastname">Nom du client.</param>
/// <param name="CheckInDate">Date d'arrivée.</param>
/// <param name="CheckOutDate">Date de départ.</param>
/// <param name="BookingStatus">Statut de la réservation (CONFIRMED, ROOM_ASSIGNED, COMPLETED, CANCELLED…).</param>
/// <param name="PaymentStatus">Statut du paiement (PENDING, SUCCESSFUL, FAILED, REFUNDED).</param>
/// <param name="TotalPrice">Prix total du séjour, en euros.</param>
/// <param name="Comment">Commentaire du client, s'il y en a un.</param>
/// <param name="RoomChangeAllowed">Indique si l'hôtel peut encore changer la chambre attribuée.</param>
/// <param name="Rooms">Chambres réservées.</param>
/// <param name="Amenities">Services additionnels réservés.</param>
public record Booking(
    int BookingId,
    string Firstname,
    string Lastname,
    DateOnly CheckInDate,
    DateOnly CheckOutDate,
    string BookingStatus,
    string PaymentStatus,
    int TotalPrice,
    string? Comment,
    bool RoomChangeAllowed,
    List<BookingRoom> Rooms,
    List<BookingAmenity> Amenities);
