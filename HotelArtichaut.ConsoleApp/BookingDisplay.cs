using HotelArtichaut.ApiClient.Models;

namespace HotelArtichaut.ConsoleApp;

// Affiche les réservations dans le terminal
public static class BookingDisplay
{
    public static void Show(List<Booking> bookings)
    {
        if (bookings.Count == 0)
        {
            Console.WriteLine("Aucune réservation sur cette période.");
            return;
        }
        foreach (Booking booking in bookings)
        {
            Console.WriteLine($"{booking.BookingId} : {booking.Firstname} {booking.Lastname}, du {booking.CheckInDate} au {booking.CheckOutDate}");
        }
    }
}