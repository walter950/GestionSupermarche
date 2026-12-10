namespace Module04_Fournisseurs_Achats_API_NET10.Models;

public sealed class StockLevel
{
    public string ProductReference { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
