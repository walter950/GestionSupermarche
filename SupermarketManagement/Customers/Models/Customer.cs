namespace SupermarketManagement.Customers.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public LoyaltyAccount LoyaltyAccount { get; set; } = new();
    public int Points => LoyaltyAccount.Points;
}
