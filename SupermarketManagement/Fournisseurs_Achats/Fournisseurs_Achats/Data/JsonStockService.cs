using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Data;

public sealed class JsonStockService : IStockService
{
    private readonly IProductCatalog _catalog;
    private readonly JsonFileStore<StockLevel> _levelStore = new("stock.json");
    private readonly JsonFileStore<StockMovement> _movementStore = new("stock-movements.json");
    private readonly List<StockLevel> _levels; private readonly List<StockMovement> _movements; private int _nextId;
    public JsonStockService(IProductCatalog catalog, IEnumerable<StockLevel> defaults)
    {
        _catalog = catalog; _levels = _levelStore.Load(); _movements = _movementStore.Load();
        if (_levels.Count == 0) { _levels.AddRange(defaults); _levelStore.Save(_levels); }
        _nextId = _movements.Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
    }
    public void RegisterStockEntry(string reference, int quantity, int orderId, string description)
    {
        if (quantity <= 0) throw new GestionException("La quantité d'entrée doit être positive.");
        var product = _catalog.FindByReference(reference) ?? throw new GestionException($"Produit {reference} absent du catalogue.");
        var level = _levels.FirstOrDefault(x => x.ProductReference.Equals(product.Reference, StringComparison.OrdinalIgnoreCase));
        if (level is null) { level = new StockLevel { ProductReference = product.Reference, ProductName = product.Name }; _levels.Add(level); }
        checked { level.Quantity += quantity; }
        _movements.Add(new StockMovement { Id = _nextId++, Type = "ENTREE", ProductReference = product.Reference, Quantity = quantity, PurchaseOrderId = orderId, Description = description, Date = DateTime.Now });
        _levelStore.Save(_levels); _movementStore.Save(_movements);
    }
    public StockLevel? GetStock(string reference) { var x = _levels.FirstOrDefault(v => v.ProductReference.Equals(reference, StringComparison.OrdinalIgnoreCase)); return x is null ? null : new StockLevel { ProductReference=x.ProductReference, ProductName=x.ProductName, Quantity=x.Quantity }; }
    public IReadOnlyList<StockLevel> GetAllStock() => _levels.OrderBy(x => x.ProductReference).ToList();
    public IReadOnlyList<StockMovement> GetMovements() => _movements.AsReadOnly();
}
