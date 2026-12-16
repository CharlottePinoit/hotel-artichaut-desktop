namespace HotelArtichaut.ConsoleApp;

// Pose des questions à l'utilisateur dans le terminal
public static class ConsoleInput
{
// Lit une variable d'environnement, ou pose la question si elle n'existe pas
    public static string ReadOrAsk(string variableName, string question, bool isSecret, string defaultValue = "")
    {
        string? value = Environment.GetEnvironmentVariable(variableName);
        if (!string.IsNullOrEmpty(value))
        {
            return value;
        }

        Console.Write(question);
        if (isSecret)
        {
            return ReadHidden();
        }
        string answer = Console.ReadLine() ?? "";

// Rien tapé : on prend la valeur par défaut
        if (answer == "")
        {
            return defaultValue;
        }

        return answer;
    }
    // Lit un texte sans l'afficher à l'écran
     private static string ReadHidden()
    {
        string text = "";
        ConsoleKeyInfo key = Console.ReadKey(intercept: true);

        while (key.Key != ConsoleKey.Enter)
        {
            if (key.Key == ConsoleKey.Backspace)
            {
                // Touche Effacer : on enlève le dernier caractère, s'il y en a un
                if (text.Length > 0)
                {
                    text = text.Substring(0, text.Length - 1);
                }
            }
            else
            {
                text += key.KeyChar;
            }
            key = Console.ReadKey(intercept: true);
        }

        Console.WriteLine();
        return text;
    }
}