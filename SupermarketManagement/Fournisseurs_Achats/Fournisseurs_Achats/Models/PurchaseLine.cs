namespace Module04_Fournisseurs_Achats_API_NET10.Models;

public sealed class PurchaseLine
{
    public int Id { get; set; }
    public string ProductReference { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int OrderedQuantity { get; set; }
    public int ReceivedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int RemainingQuantity => OrderedQuantity - ReceivedQuantity;
    public decimal LineTotal => OrderedQuantity * UnitPrice;
}
