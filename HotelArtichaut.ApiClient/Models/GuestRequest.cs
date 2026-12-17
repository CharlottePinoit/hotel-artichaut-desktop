namespace HotelArtichaut.ApiClient.Models;

// Client sans compte, pour qui on fait une réservation
public record GuestRequest(
    string Lastname,
    string Firstname,
    string Email,
    string PhoneNumber,
    AddressRequest Address,
    bool IsPro = false);