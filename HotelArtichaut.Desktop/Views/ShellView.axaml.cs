using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace HotelArtichaut.Desktop.Views;

/// <summary>
/// Cadre de l'application après connexion : bandeau, menu et page sélectionnée (voir ShellViewModel).
/// </summary>
public partial class ShellView : UserControl
{
    /// <summary>
    /// Crée la vue et charge son XAML.
    /// </summary>
    public ShellView()
    {
        InitializeComponent();
    }
}