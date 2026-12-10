namespace SupermarketManagement.Sales.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = "Client de passage";
    public List<SaleLine> Lines { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];
    public decimal SubTotal { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public bool IsCancelled { get; set; }
}
