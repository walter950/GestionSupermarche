using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Data;

/// <summary>Stock de démonstration qui implémente l'API IStockService.</summary>
public sealed class InMemoryStockService : IStockService
{
    private readonly IProductCatalog _catalog;
    private readonly Dictionary<string, StockLevel> _levels = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<StockMovement> _movements = new();
    private int _nextMovementId = 1;

    public InMemoryStockService(IProductCatalog catalog, IEnumerable<StockLevel> initialStock)
    {
        _catalog = catalog;
        foreach (StockLevel level in initialStock)
        {
            _levels[level.ProductReference] = new StockLevel
            {
                ProductReference = level.ProductReference,
                ProductName = level.ProductName,
                Quantity = level.Quantity
            };
        }
    }

    public void RegisterStockEntry(string productReference, int quantity, int purchaseOrderId, string description)
    {
        if (quantity <= 0) throw new GestionException("La quantité d'entrée doit être supérieure à zéro.");
        ProductInfo product = _catalog.FindByReference(productReference)
            ?? throw new GestionException($"Produit {productReference} absent du catalogue.");

        _levels.TryGetValue(product.Reference, out StockLevel? existingLevel);
        StockLevel level = existingLevel ?? new StockLevel
        {
            ProductReference = product.Reference,
            ProductName = product.Name,
            Quantity = 0
        };
        if (existingLevel is null) _levels.Add(product.Reference, level);

        checked { level.Quantity += quantity; }
        _movements.Add(new StockMovement
        {
            Id = _nextMovementId++, Date = DateTime.Now, Type = "ENTREE",
            ProductReference = product.Reference, Quantity = quantity,
            PurchaseOrderId = purchaseOrderId, Description = description
        });
    }

    public StockLevel? GetStock(string productReference) =>
        _levels.TryGetValue(productReference, out StockLevel? level)
            ? new StockLevel { ProductReference = level.ProductReference, ProductName = level.ProductName, Quantity = level.Quantity }
            : null;

    public IReadOnlyList<StockLevel> GetAllStock() => _levels.Values
        .OrderBy(level => level.ProductReference)
        .Select(level => new StockLevel { ProductReference = level.ProductReference, ProductName = level.ProductName, Quantity = level.Quantity })
        .ToList();

    public IReadOnlyList<StockMovement> GetMovements() => _movements.AsReadOnly();
}
