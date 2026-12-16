using HotelArtichaut.ApiClient.Models;

namespace HotelArtichaut.ConsoleApp;

// Affiche les chambres disponibles dans le terminal
public static class RoomDisplay
{
    public static void Show(List<AvailableRoom> rooms)
    {
        if (rooms.Count == 0)
        {
            Console.WriteLine("Aucune chambre disponible pour cette demande.");
            return;
        }
        foreach (AvailableRoom room in rooms)
        {
            Console.WriteLine($"Chambre {room.Number} : {room.Name}, étage {room.Floor}, {room.MaxCapacity} personnes maximum");
        }
    }
}