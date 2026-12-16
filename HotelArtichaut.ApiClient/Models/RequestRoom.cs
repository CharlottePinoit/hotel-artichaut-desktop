namespace HotelArtichaut.ApiClient.Models;

// Ce qu'on envoie à l'API pour chercher une chambre disponible
public record RequestRoom(DateOnly CheckIn, DateOnly CheckOut, int GuestNumber);