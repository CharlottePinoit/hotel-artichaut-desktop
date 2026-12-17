namespace HotelArtichaut.ApiClient.Models;

// Adresse d'un client. Country : code du pays en 2 lettres majuscules (FR, CH…)
public record AddressRequest(string Street, string PostalCode, string City, string Country);