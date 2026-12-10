using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Interfaces;

/// <summary>API interne de lecture du catalogue appartenant au module Produits (membre 2).</summary>
public interface IProductCatalog
{
    ProductInfo? FindByReference(string reference);
    IReadOnlyList<ProductInfo> GetAll();
}
