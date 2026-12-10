using System.Globalization;

namespace Module04_Fournisseurs_Achats_API_NET10.Core;

internal static class ConsoleHelper
{
    public static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write($"{label} : ");
            string value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value)) return value;
            WriteWarning("Cette valeur est obligatoire.");
        }
    }

    public static int ReadPositiveInt(string label)
    {
        while (true)
        {
            Console.Write($"{label} : ");
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0) return value;
            WriteWarning("Saisissez un entier supérieur à zéro.");
        }
    }

    public static decimal ReadPositiveDecimal(string label)
    {
        while (true)
        {
            Console.Write($"{label} : ");
            string raw = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');
            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) && value > 0)
                return value;
            WriteWarning("Saisissez un montant positif. Exemple : 1250 ou 1250,50.");
        }
    }

    public static int ReadMenuChoice()
    {
        Console.Write("Votre choix : ");
        return int.TryParse(Console.ReadLine(), out int choice) ? choice : -1;
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Appuyez sur Entrée pour continuer...");
        Console.ReadLine();
    }

    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
