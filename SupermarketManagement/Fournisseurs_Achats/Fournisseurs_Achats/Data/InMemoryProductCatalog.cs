using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Data;

/// <summary>Catalogue de démonstration. À remplacer par un adaptateur du membre 2 en intégration.</summary>
public sealed class InMemoryProductCatalog : IProductCatalog
{
    private readonly List<ProductInfo> _products;

    public InMemoryProductCatalog(IEnumerable<ProductInfo> products)
    {
        _products = products.ToList();
    }

    public ProductInfo? FindByReference(string reference) =>
        _products.FirstOrDefault(product =>
            product.IsActive && product.Reference.Equals(reference.Trim(), StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<ProductInfo> GetAll() => _products.AsReadOnly();
}
