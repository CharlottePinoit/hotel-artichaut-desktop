namespace HotelArtichaut.ApiClient;

// Réservation refusée pour une raison connue. Le message peut être montré à l'employé
public class BookingRefusedException : Exception
{
    public BookingRefusedException(string message) : base(message)
    {
    }
}