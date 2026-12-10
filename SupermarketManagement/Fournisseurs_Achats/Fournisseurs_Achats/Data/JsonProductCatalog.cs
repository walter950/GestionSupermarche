using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Data;

/// <summary>Catalogue JSON de démonstration. En intégration, remplacer par l'adaptateur du membre 2.</summary>
public sealed class JsonProductCatalog : IProductCatalog
{
    private readonly JsonFileStore<ProductInfo> _store = new("products.json");
    private readonly List<ProductInfo> _items;
    public JsonProductCatalog(IEnumerable<ProductInfo> defaults)
    {
        _items = _store.Load();
        if (_items.Count == 0) { _items.AddRange(defaults); _store.Save(_items); }
    }
    public ProductInfo? FindByReference(string reference) => _items.FirstOrDefault(x => x.IsActive && x.Reference.Equals(reference.Trim(), StringComparison.OrdinalIgnoreCase));
    public IReadOnlyList<ProductInfo> GetAll() => _items.AsReadOnly();
}
