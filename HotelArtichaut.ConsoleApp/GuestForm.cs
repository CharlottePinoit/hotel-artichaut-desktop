using HotelArtichaut.ApiClient.Models;

namespace HotelArtichaut.ConsoleApp;

// Demande les informations du client dans le terminal
public static class GuestForm
{
    public static GuestRequest Ask()
    {
        string lastname = ConsoleInput.AskText("Nom");
        string firstname = ConsoleInput.AskText("Prénom");
        string email = ConsoleInput.AskText("Email du client");
        string phoneNumber = ConsoleInput.AskText("Téléphone");

        string street = ConsoleInput.AskText("Adresse (numéro et rue)");
        string postalCode = ConsoleInput.AskText("Code postal");
        string city = ConsoleInput.AskText("Ville");
        // Majuscules automatiques : « fr » devient « FR »
        string country = ConsoleInput.AskText("Pays (FR, CH...)").ToUpperInvariant();

        AddressRequest address = new AddressRequest(street, postalCode, city, country);
        return new GuestRequest(lastname, firstname, email, phoneNumber, address);
    }
}