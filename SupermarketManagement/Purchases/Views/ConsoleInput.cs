using System.Globalization;
namespace SupermarketManagement.Purchases.Views;
internal static class ConsoleInput
{
    public static string Required(string label) { while(true) { Console.Write($"{label} : "); var s=Console.ReadLine()?.Trim()??""; if(s.Length>0)return s; Console.WriteLine("Champ obligatoire."); } }
    public static int Int(string label, int min=1) { while(true) { Console.Write($"{label} : "); if(int.TryParse(Console.ReadLine(),out var n)&&n>=min)return n; Console.WriteLine($"Entier attendu (minimum {min})."); } }
    public static decimal Money(string label) { while(true) { Console.Write($"{label} : "); var s=(Console.ReadLine()??"").Trim().Replace(',','.'); if(decimal.TryParse(s,NumberStyles.Number,CultureInfo.InvariantCulture,out var n)&&n>0)return n; Console.WriteLine("Montant positif attendu."); } }
}
