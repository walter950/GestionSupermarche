using SupermarketManagement.Products.Models;
using SupermarketManagement.Products.Services.Interfaces;
using SupermarketManagement.Purchases.Interfaces;
using SupermarketManagement.Purchases.Models;

namespace SupermarketManagement.Purchases.Data;

/// <summary>
/// Adaptateur du module achats vers le catalogue unique du membre 2.
/// La référence saisie est l'ID du produit affiché dans la liste.
/// </summary>
public sealed class ProductCatalogAdapter : IProductCatalog
{
    private readonly IProductService _products;

    public ProductCatalogAdapter(IProductService products) => _products = products;

    public IReadOnlyList<ProductInfo> GetAll() => _products.GetAll()
        .Where(product => product.IsActive)
        .Select(product => new ProductInfo
        {
            Reference = product.Id.ToString(),
            Name = product.Name,
            PurchasePrice = product.PurchasePrice,
            CurrentStock = product.Quantity
        })
        .ToList();

    public ProductInfo? FindByReference(string reference)
    {
        if (string.IsNullOrWhiteSpace(reference)) return null;

        Product? product = null;
        if (int.TryParse(reference.Trim(), out int productId))
        {
            product = _products.GetById(productId);
        }
        else
        {
            product = _products.GetAll().FirstOrDefault(item =>
                item.IsActive && !string.IsNullOrWhiteSpace(item.Barcode) &&
                item.Barcode.Equals(reference.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (product is null || !product.IsActive) return null;

        return new ProductInfo
        {
            Reference = product.Id.ToString(),
            Name = product.Name,
            PurchasePrice = product.PurchasePrice,
            CurrentStock = product.Quantity
        };
    }
}
