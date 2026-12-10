namespace SupermarketManagement.Purchases.Models;

public class PurchaseLine
{
    public int Id { get; set; }
    public string ProductReference { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int OrderedQuantity { get; set; }
    public int ReceivedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int RemainingQuantity => OrderedQuantity - ReceivedQuantity;
    public decimal LineTotal => OrderedQuantity * UnitPrice;
}
