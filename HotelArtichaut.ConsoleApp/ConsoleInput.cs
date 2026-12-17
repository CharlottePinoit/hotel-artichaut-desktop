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
    // Demande une date, et recommence tant que la réponse n'est pas une date correcte
    public static DateOnly AskDate(string question)
    {
        // Exemple écrit au format de la machine : 16/12/2026 en France, 12/16/2026 aux États-Unis
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        while (true)
        {
            Console.Write($"{question} (ex. {today}) : ");

            // TryParse essaie de transformer le texte en date, au format de la machine
            if (DateOnly.TryParse(Console.ReadLine(), out DateOnly date))
            {
                return date;
            }

            Console.WriteLine("Date incorrecte, réessaie.");
        }
    }
    // Demande un nombre entier d'au moins 1, et recommence tant que la réponse n'est pas correcte
    public static int AskNumber(string question)
    {
        while (true)
        {
            Console.Write($"{question} : ");

            if (int.TryParse(Console.ReadLine(), out int number) && number >= 1)
            {
                return number;
            }

            Console.WriteLine("Nombre incorrect, réessaie.");
        }
    }
    // Demande un texte, et recommence tant que la réponse est vide
    public static string AskText(string question)
    {
        while (true)
        {
            Console.Write($"{question} : ");

            // Trim enlève les espaces au début et à la fin
            string answer = (Console.ReadLine() ?? "").Trim();
            if (answer != "")
            {
                return answer;
            }

            Console.WriteLine("Cette information est obligatoire.");
        }
    }
}