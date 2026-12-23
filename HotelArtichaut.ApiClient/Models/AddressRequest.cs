namespace HotelArtichaut.ApiClient.Models;

/// <summary>
/// Adresse d'un client, envoyée avec une réservation.
/// </summary>
/// <param name="Street">Numéro et nom de la rue.</param>
/// <param name="PostalCode">Code postal.</param>
/// <param name="City">Ville.</param>
/// <param name="Country">Code du pays en 2 lettres majuscules (FR, CH…), comme en base de données.</param>
public record AddressRequest(string Street, string PostalCode, string City, string Country);
