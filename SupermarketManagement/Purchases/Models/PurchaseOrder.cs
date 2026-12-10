namespace SupermarketManagement.Purchases.Models;

public class PurchaseOrder
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public List<PurchaseLine> Lines { get; set; } = [];
    public PurchaseStatus Status { get; set; } = PurchaseStatus.EnAttente;
    public decimal TotalHT => Lines.Sum(x => x.LineTotal);
    public decimal TotalTTC { get; set; }
}
