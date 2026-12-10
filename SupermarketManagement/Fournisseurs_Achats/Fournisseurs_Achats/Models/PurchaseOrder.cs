namespace Module04_Fournisseurs_Achats_API_NET10.Models;

public sealed class PurchaseOrder
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public List<PurchaseLine> Lines { get; set; } = new();
    public PurchaseStatus Status { get; set; } = PurchaseStatus.EnAttente;
    public decimal VatRate { get; set; }
    public decimal TotalHT => Lines.Sum(line => line.LineTotal);
    public decimal TotalTVA => Math.Round(TotalHT * VatRate, 0, MidpointRounding.AwayFromZero);
    public decimal TotalTTC => TotalHT + TotalTVA;
}
