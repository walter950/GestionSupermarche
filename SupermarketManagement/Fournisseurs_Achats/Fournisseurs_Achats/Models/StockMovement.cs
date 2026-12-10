namespace Module04_Fournisseurs_Achats_API_NET10.Models;

public sealed class StockMovement
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Type { get; set; } = "ENTREE";
    public string ProductReference { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int PurchaseOrderId { get; set; }
    public string Description { get; set; } = string.Empty;
}
