namespace HotelArtichaut.ApiClient;

/// <summary>
/// Réservation refusée pour une raison connue. Le message peut être montré tel quel à l'employé.
/// </summary>
public class BookingRefusedException : Exception
{
    /// <summary>
    /// Crée l'exception avec la raison du refus.
    /// </summary>
    /// <param name="message">Raison du refus, compréhensible par l'employé.</param>
    public BookingRefusedException(string message) : base(message)
    {
    }
}
