using Avalonia.Controls;

namespace HotelArtichaut.Desktop.Views;

/// <summary>
/// Fenêtre principale de l'application : affiche la page courante du MainViewModel.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// Crée la vue et charge son XAML.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
    }
}