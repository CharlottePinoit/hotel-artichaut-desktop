namespace HotelArtichaut.ApiClient.Models;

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