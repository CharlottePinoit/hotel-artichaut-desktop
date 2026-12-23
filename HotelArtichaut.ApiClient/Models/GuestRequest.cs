namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Client sans compte, pour qui la réception fait une réservation.
/// </summary>
/// <param name="Lastname">Nom.</param>
/// <param name="Firstname">Prénom.</param>
/// <param name="Email">Adresse email, au format nom@domaine.fr.</param>
/// <param name="PhoneNumber">Numéro de téléphone (20 caractères au plus).</param>
/// <param name="Address">Adresse postale.</param>
/// <param name="IsPro">Indique s'il s'agit d'une adresse professionnelle.</param>
public record GuestRequest(
    string Lastname,
    string Firstname,
    string Email,
    string PhoneNumber,
    AddressRequest Address,
    bool IsPro = false);
