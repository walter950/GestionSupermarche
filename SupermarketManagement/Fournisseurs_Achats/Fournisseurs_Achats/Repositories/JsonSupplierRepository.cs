using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Repositories;

public sealed class JsonSupplierRepository : ISupplierRepository
{
    private readonly JsonFileStore<Supplier> _store = new("suppliers.json");
    private readonly List<Supplier> _items; private int _nextId;
    public JsonSupplierRepository() { _items = _store.Load(); _nextId = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1; }
    public IReadOnlyList<Supplier> GetAll() => _items.AsReadOnly();
    public Supplier? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
    public void Add(Supplier item) { item.Id = _nextId++; _items.Add(item); _store.Save(_items); }
    public void Update(Supplier item) { int i = _items.FindIndex(x => x.Id == item.Id); if (i < 0) throw new InvalidOperationException("Fournisseur introuvable."); _items[i] = item; _store.Save(_items); }
}
