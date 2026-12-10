using SupermarketManagement.Customers.Models;

namespace SupermarketManagement.Customers.Services.Interfaces;

public interface ICustomerService
{
    IReadOnlyList<Customer> GetAll();
    Customer? GetById(int id);
    IReadOnlyList<Customer> Search(string keyword);
    Customer Add(Customer customer);
    void Update(Customer customer);
    void Deactivate(int id);
    void AddLoyaltyPoints(int customerId, decimal purchaseAmount);
    void RemoveLoyaltyPoints(int customerId, decimal purchaseAmount);
    IReadOnlyList<Customer> GetLoyaltyRanking();
}
