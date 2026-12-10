using SupermarketManagement.Core;
using SupermarketManagement.Customers.Models;
using SupermarketManagement.Customers.Repositories.Interfaces;
using SupermarketManagement.Customers.Services.Interfaces;

namespace SupermarketManagement.Customers.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    public CustomerService(ICustomerRepository repository) => _repository = repository;
    public IReadOnlyList<Customer> GetAll() => _repository.GetAll().Where(c => c.IsActive).ToList();
    public Customer? GetById(int id) => _repository.GetById(id);
    public IReadOnlyList<Customer> Search(string keyword) => GetAll()
        .Where(c => c.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || c.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
    public Customer Add(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.FullName)) throw new GestionException("Le nom du client est obligatoire.");
        if (!string.IsNullOrWhiteSpace(customer.Phone) && GetAll().Any(c => c.Phone == customer.Phone))
            throw new GestionException("Ce numéro de téléphone est déjà enregistré.");
        customer.FullName = customer.FullName.Trim(); return _repository.Add(customer);
    }
    public void Update(Customer customer)
    {
        if (_repository.GetById(customer.Id) is null) throw new GestionException("Client introuvable.");
        if (string.IsNullOrWhiteSpace(customer.FullName)) throw new GestionException("Le nom est obligatoire.");
        _repository.Update(customer);
    }
    public void Deactivate(int id)
    {
        if (_repository.GetById(id) is null) throw new GestionException("Client introuvable.");
        _repository.Deactivate(id);
    }
    public void AddLoyaltyPoints(int customerId, decimal purchaseAmount)
    {
        Customer customer = _repository.GetById(customerId) ?? throw new GestionException("Client introuvable.");
        if (purchaseAmount < 0) throw new GestionException("Montant d'achat invalide.");
        customer.LoyaltyAccount.Points += (int)Math.Floor(purchaseAmount / 1000m);
        customer.LoyaltyAccount.LastActivity = DateTime.Now;
    }

    public void RemoveLoyaltyPoints(int customerId, decimal purchaseAmount)
    {
        Customer customer = _repository.GetById(customerId) ?? throw new GestionException("Client introuvable.");
        if (purchaseAmount < 0) throw new GestionException("Montant d'achat invalide.");
        int pointsToRemove = (int)Math.Floor(purchaseAmount / 1000m);
        customer.LoyaltyAccount.Points = Math.Max(0, customer.LoyaltyAccount.Points - pointsToRemove);
        customer.LoyaltyAccount.LastActivity = DateTime.Now;
    }

    // Lambda obligatoire n°4 : classement des clients du plus grand au plus petit nombre de points.
    public IReadOnlyList<Customer> GetLoyaltyRanking() => GetAll()
        .OrderByDescending(customer => customer.Points).ToList();
}
