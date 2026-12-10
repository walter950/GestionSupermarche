using SupermarketManagement.Products.Models;
using SupermarketManagement.Purchases.Models;
using SupermarketManagement.Products.Services.Interfaces;
using SupermarketManagement.Purchases.Interfaces;

namespace SupermarketManagement.Purchases.Data;

/// <summary>
/// Adaptateur d'intégration : les entrées provenant des achats sont appliquées
/// au même ProductService que celui utilisé par les ventes et la gestion du stock.
/// </summary>
public sealed class ProductStockAdapter : IStockService
{
    private readonly IProductService _products;
    private readonly IProductCatalog _catalog;

    public ProductStockAdapter(IProductService products, IProductCatalog catalog)
    {
        _products = products;
        _catalog = catalog;
    }

    public void RegisterStockEntry(string productReference, int quantity, int purchaseOrderId, string description)
    {
        if (quantity <= 0)
            throw new SupermarketManagement.Core.GestionException("La quantité réceptionnée doit être supérieure à zéro.");

        ProductInfo info = _catalog.FindByReference(productReference)
            ?? throw new SupermarketManagement.Core.GestionException($"Produit {productReference} introuvable dans le catalogue partagé.");

        if (!int.TryParse(info.Reference, out int productId))
            throw new SupermarketManagement.Core.GestionException("La référence du produit ne correspond pas à un identifiant valide.");

        _products.RegisterStockMovement(
            productId,
            quantity,
            StockMovementType.Entry,
            $"Commande fournisseur #{purchaseOrderId} — {description}");

        Console.WriteLine($"[STOCK] {info.Name} : +{quantity} unité(s). Mouvement ENTREE enregistré.");
    }

    public void DisplayStock()
    {
        Console.WriteLine("\n========== STOCK PARTAGÉ ==========");
        foreach (var product in _products.GetAll().OrderBy(product => product.Name))
            Console.WriteLine($"ID {product.Id} | {product.Name} | Stock : {product.Quantity}");

        Console.WriteLine("\n========== DERNIERS MOUVEMENTS ==========");
        var movements = _products.GetMovements().OrderByDescending(item => item.Date).Take(20).ToList();
        if (movements.Count == 0) Console.WriteLine("Aucun mouvement enregistré.");
        foreach (var movement in movements)
            Console.WriteLine($"{movement.Date:dd/MM/yyyy HH:mm} | {movement.Type} | {movement.ProductName} | {movement.Quantity} | {movement.Reason}");
    }
}
