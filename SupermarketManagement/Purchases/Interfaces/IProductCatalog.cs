using SupermarketManagement.Purchases.Models;

namespace SupermarketManagement.Purchases.Interfaces;

/// <summary>Contrat d'accès au catalogue unique du membre 2.</summary>
public interface IProductCatalog
{
    IReadOnlyList<ProductInfo> GetAll();
    ProductInfo? FindByReference(string reference);
}
