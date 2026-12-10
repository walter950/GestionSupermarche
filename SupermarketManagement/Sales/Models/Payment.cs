namespace SupermarketManagement.Sales.Models;

public enum PaymentMethod { Cash = 1, MobileMoney = 2 }

public class Payment
{
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
}
