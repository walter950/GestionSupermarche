using SupermarketManagement.Core;
using SupermarketManagement.Customers.Services.Interfaces;
using SupermarketManagement.Products.Models;
using SupermarketManagement.Products.Services.Interfaces;
using SupermarketManagement.Sales.Models;
using SupermarketManagement.Sales.Repositories.Interfaces;
using SupermarketManagement.Sales.Services.Interfaces;

namespace SupermarketManagement.Sales.Services.Implementations;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _repository;
    private readonly IProductService _products;
    private readonly ICustomerService _customers;

    public SaleService(ISaleRepository repository, IProductService products, ICustomerService customers)
    { _repository = repository; _products = products; _customers = customers; }

    public Sale CreateSale(IReadOnlyCollection<SaleLineRequest> requests, decimal discountPercent,
        IReadOnlyCollection<Payment> payments, int? customerId)
    {
        if (requests.Count == 0) throw new GestionException("Le panier est vide.");
        if (discountPercent < 0 || discountPercent > 100) throw new GestionException("La remise doit être comprise entre 0 et 100 %.");
        if (payments.Count == 0 || payments.Any(p => p.Amount <= 0)) throw new GestionException("Les paiements doivent être supérieurs à zéro.");

        var lines = new List<SaleLine>();
        var consolidatedRequests = requests.GroupBy(r => r.ProductId)
            .Select(group => new SaleLineRequest(group.Key, group.Sum(item => item.Quantity))).ToList();
        foreach (var request in consolidatedRequests)
        {
            if (request.Quantity <= 0) throw new GestionException("La quantité doit être supérieure à zéro.");
            Product product = _products.GetById(request.ProductId) ?? throw new GestionException($"Produit #{request.ProductId} introuvable.");
            if (!product.IsActive) throw new GestionException($"Le produit {product.Name} est désactivé.");
            if (product.Quantity < request.Quantity) throw new GestionException($"Stock insuffisant pour {product.Name}. Disponible : {product.Quantity}.");
            lines.Add(new SaleLine { ProductId = product.Id, ProductName = product.Name, UnitPrice = product.SellingPrice, Quantity = request.Quantity });
        }

        // Lambda obligatoire n°2 : calcule le sous-total de toutes les lignes du panier.
        decimal subTotal = lines.Sum(line => line.UnitPrice * line.Quantity);
        decimal discountAmount = Math.Round(subTotal * discountPercent / 100m, 0);
        decimal total = Math.Round(subTotal - discountAmount, 0);
        decimal paid = payments.Sum(p => p.Amount);
        if (paid != total) throw new GestionException($"Le total des paiements ({paid:N0}) doit être égal au total de la vente ({total:N0}).");

        string customerName = "Client de passage";
        if (customerId.HasValue)
        {
            var customer = _customers.GetById(customerId.Value) ?? throw new GestionException("Client introuvable.");
            customerName = customer.FullName;
        }

        var sale = new Sale
        {
            CustomerId = customerId, CustomerName = customerName, Lines = lines,
            Payments = payments.Select(p => new Payment { Method = p.Method, Amount = p.Amount }).ToList(),
            SubTotal = subTotal, DiscountPercent = discountPercent,
            DiscountAmount = discountAmount, Total = total
        };

        var applied = new List<SaleLine>();
        foreach (var line in lines)
        {
            _products.RegisterStockMovement(line.ProductId, line.Quantity, StockMovementType.Exit, "Vente en caisse");
            applied.Add(line);
        }
        try
        {
            _repository.Add(sale);
        }
        catch
        {
            foreach (var line in applied)
                _products.RegisterStockMovement(line.ProductId, line.Quantity, StockMovementType.Entry, "Annulation technique d'une vente non enregistrée");
            throw;
        }
        if (customerId.HasValue) _customers.AddLoyaltyPoints(customerId.Value, total);
        return sale;
    }

    public void CancelSale(int saleId)
    {
        Sale sale = _repository.GetById(saleId) ?? throw new GestionException("Vente introuvable.");
        if (sale.IsCancelled) throw new GestionException("Cette vente est déjà annulée.");
        foreach (var line in sale.Lines)
            _products.RegisterStockMovement(line.ProductId, line.Quantity, StockMovementType.Entry, $"Annulation vente #{sale.Id}");
        if (sale.CustomerId.HasValue)
            _customers.RemoveLoyaltyPoints(sale.CustomerId.Value, sale.Total);
        sale.IsCancelled = true;
        _repository.Update(sale);
    }

    public IReadOnlyList<Sale> GetAll() => _repository.GetAll();
    public Sale? GetById(int id) => _repository.GetById(id);
}
