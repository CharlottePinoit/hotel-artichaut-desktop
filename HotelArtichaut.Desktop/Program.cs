using Avalonia;
using System;

namespace HotelArtichaut.Desktop;

/// <summary>
/// Point d'entrée du programme : configure et démarre Avalonia.
/// </summary>
sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    /// <summary>
    /// Démarre l'application de bureau.
    /// </summary>
    /// <param name="args">Arguments de la ligne de commande.</param>
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    /// <summary>
    /// Configure Avalonia. Ne pas supprimer : aussi utilisé par l'aperçu de l'IDE.
    /// </summary>
    /// <returns>Le constructeur d'application configuré.</returns>
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}