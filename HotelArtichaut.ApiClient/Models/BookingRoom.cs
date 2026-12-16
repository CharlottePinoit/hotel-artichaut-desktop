namespace HotelArtichaut.ApiClient.Models;

public record BookingRoom(
    int RoomId,
    string RoomNumber,
    int RoomTypeId,
    string RoomType,
    int GuestCount);