using SupermarketManagement.Core;
using SupermarketManagement.Customers.Models;
using SupermarketManagement.Customers.Repositories.Interfaces;
namespace SupermarketManagement.Customers.Repositories.Implementations;
public class CustomerRepository : ICustomerRepository
{
 private readonly JsonFileStore<Customer> _store=new("customers.json"); private readonly List<Customer> _customers; private int _nextId;
 public CustomerRepository(){_customers=_store.Load();_nextId=_customers.Select(x=>x.Id).DefaultIfEmpty(0).Max()+1;}
 public IReadOnlyList<Customer> GetAll()=>_customers.AsReadOnly(); public Customer? GetById(int id)=>_customers.FirstOrDefault(c=>c.Id==id);
 public Customer Add(Customer customer){customer.Id=_nextId++;_customers.Add(customer);_store.Save(_customers);return customer;}
 public void Update(Customer customer){var existing=GetById(customer.Id);if(existing is null)return;existing.FullName=customer.FullName;existing.Phone=customer.Phone;existing.Email=customer.Email;_store.Save(_customers);}
 public void Deactivate(int id){var customer=GetById(id);if(customer is not null){customer.IsActive=false;_store.Save(_customers);}}
}
