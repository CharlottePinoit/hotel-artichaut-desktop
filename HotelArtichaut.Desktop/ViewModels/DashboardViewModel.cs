using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HotelArtichaut.ApiClient;
using HotelArtichaut.ApiClient.Models;
using HotelArtichaut.Desktop.Models;

namespace HotelArtichaut.Desktop.ViewModels;

/// <summary>
/// Tableau de bord de la réception : chiffres du jour et réservations de la semaine.
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly ArtichautApiClient _apiClient;

    /// <summary>
    /// Crée le tableau de bord.
    /// </summary>
    /// <param name="apiClient">Client de l'API, déjà connecté (fourni par le conteneur).</param>
    public DashboardViewModel(ArtichautApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <summary>Date du jour en toutes lettres, au format de la machine.</summary>
    public string TodayLabel { get; } = DateTime.Today.ToString("D");

    /// <summary>Réservations des clients présents dans les 7 prochains jours, hors annulations.</summary>
    public ObservableCollection<BookingRow> WeekBookings { get; } = [];

    /// <summary>Nombre d'arrivées prévues aujourd'hui.</summary>
    [ObservableProperty]
    public partial int ArrivalsToday { get; set; }

    /// <summary>Nombre de départs prévus aujourd'hui.</summary>
    [ObservableProperty]
    public partial int DeparturesToday { get; set; }

    /// <summary>Nombre de réservations dont les clients dorment à l'hôtel ce soir.</summary>
    [ObservableProperty]
    public partial int GuestsPresentToday { get; set; }

    /// <summary>Message d'erreur affiché en haut de la page, ou null.</summary>
    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    /// <summary>Charge les réservations dès que la page s'affiche.</summary>
    public override void OnNavigatedTo()
    {
        LoadCommand.Execute(null);
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        ErrorMessage = null;
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        try
        {
            List<Booking> bookings = await _apiClient.GetBookingsAsync(today, today.AddDays(6));
            List<Booking> activeBookings = bookings
                .Where(booking => booking.BookingStatus != "CANCELLED")
                .OrderBy(booking => booking.CheckInDate)
                .ToList();

            ArrivalsToday = activeBookings.Count(booking => booking.CheckInDate == today);
            DeparturesToday = activeBookings.Count(booking => booking.CheckOutDate == today);
            GuestsPresentToday = activeBookings.Count(booking => booking.CheckInDate <= today && booking.CheckOutDate > today);

            WeekBookings.Clear();
            foreach (Booking booking in activeBookings)
            {
                WeekBookings.Add(BookingRow.FromBooking(booking));
            }
        }
        catch (HttpRequestException exception)
            when (exception.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            ErrorMessage = "Accès refusé : ce compte n'a pas le droit de consulter les réservations.";
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Serveur injoignable : impossible de charger les réservations.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "Le serveur ne répond pas : réessayez avec « Actualiser ».";
        }
        catch (JsonException)
        {
            ErrorMessage = "Réponse du serveur illisible.";
        }
    }
}