using System.Linq;
using HotelArtichaut.ApiClient.Models;

namespace HotelArtichaut.Desktop.Models;

/// <summary>
/// Une ligne du tableau des réservations, déjà mise en forme pour l'affichage.
/// </summary>
/// <param name="BookingId">Numéro de la réservation.</param>
/// <param name="Client">Nom du client au format « J. Martin ».</param>
/// <param name="Rooms">Numéros des chambres, séparés par des virgules.</param>
/// <param name="CheckIn">Date d'arrivée, au format de la machine.</param>
/// <param name="CheckOut">Date de départ, au format de la machine.</param>
/// <param name="Status">Statut de la réservation, en français.</param>
public record BookingRow(int BookingId, string Client, string Rooms, string CheckIn, string CheckOut, string Status)
{
    /// <summary>
    /// Prépare l'affichage d'une réservation reçue de l'API.
    /// </summary>
    /// <param name="booking">Réservation reçue de l'API.</param>
    /// <returns>La ligne prête à afficher.</returns>
    public static BookingRow FromBooking(Booking booking)
    {
        // Défensif : un prénom vide ou une réservation sans chambre ne doivent pas faire planter l'affichage
        string initial = string.IsNullOrWhiteSpace(booking.Firstname) ? string.Empty : $"{booking.Firstname.Trim()[0]}. ";
        string rooms = booking.Rooms is null || booking.Rooms.Count == 0
            ? "—"
            : string.Join(", ", booking.Rooms.Select(room => room.RoomNumber));

        // "d" : date courte selon la culture de la machine (22/12/2026 en France, 12/22/2026 aux États-Unis)
        return new BookingRow(
            booking.BookingId,
            initial + booking.Lastname,
            rooms,
            booking.CheckInDate.ToString("d"),
            booking.CheckOutDate.ToString("d"),
            TranslateStatus(booking.BookingStatus));
    }

    // Traduit le statut de l'API (en anglais, en majuscules) pour la réceptionniste
    private static string TranslateStatus(string status) => status switch
    {
        "CONFIRMED" => "Confirmée",
        "ROOM_ASSIGNED" => "Chambre attribuée",
        "COMPLETED" => "Terminée",
        "PENDING_PAYMENT" => "Paiement en attente",
        "CANCELLED" => "Annulée",
        _ => status
    };
}