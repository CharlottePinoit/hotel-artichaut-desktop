using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace HotelArtichaut.Desktop.Views;

/// <summary>
/// Tableau de bord de la réception (voir DashboardViewModel).
/// </summary>
public partial class DashboardView : UserControl
{
    /// <summary>
    /// Crée la vue et charge son XAML.
    /// </summary>
    public DashboardView()
    {
        InitializeComponent();
    }
}