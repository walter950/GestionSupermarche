using SupermarketManagement.Customers.Models;

namespace SupermarketManagement.Customers.Repositories.Interfaces;

public interface ICustomerRepository
{
    IReadOnlyList<Customer> GetAll();
    Customer? GetById(int id);
    Customer Add(Customer customer);
    void Update(Customer customer);
    void Deactivate(int id);
}
