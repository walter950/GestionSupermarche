namespace SupermarketManagement.Products.Models;

public enum StockMovementType { Entry = 1, Exit = 2, Loss = 3 }

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public StockMovementType Type { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
}
