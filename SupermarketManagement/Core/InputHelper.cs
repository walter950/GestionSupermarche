using System.Globalization;

namespace SupermarketManagement.Core;

/// <summary>Centralise les saisies console afin d'éviter de répéter les validations.</summary>
public static class InputHelper
{
    public static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            Console.WriteLine("Cette valeur est obligatoire.");
        }
    }

    public static string ReadOptional(string label)
    {
        Console.Write(label);
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    public static int ReadInt(string label, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(label);
            string? raw = Console.ReadLine();
            if (int.TryParse(raw, out int value) && value >= min && value <= max) return value;
            Console.WriteLine($"Saisissez un nombre entier compris entre {min} et {max}.");
        }
    }

    public static decimal ReadDecimal(string label, decimal min = decimal.MinValue, decimal max = decimal.MaxValue)
    {
        while (true)
        {
            Console.Write(label);
            string raw = (Console.ReadLine() ?? string.Empty).Trim().Replace(" ", "").Replace(',', '.');
            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                && value >= min && value <= max)
                return value;
            Console.WriteLine($"Saisissez un montant compris entre {min} et {max}.");
        }
    }

    public static bool ReadYesNo(string label)
    {
        while (true)
        {
            Console.Write($"{label} (O/N) : ");
            string value = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
            if (value is "O" or "OUI") return true;
            if (value is "N" or "NON") return false;
            Console.WriteLine("Répondez par O ou N.");
        }
    }

    public static void Pause()
    {
        Console.WriteLine("\nAppuyez sur Entrée pour continuer...");
        Console.ReadLine();
    }
}
