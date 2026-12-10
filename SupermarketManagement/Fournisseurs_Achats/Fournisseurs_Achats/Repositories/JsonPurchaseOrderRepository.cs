using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Repositories;

public sealed class JsonPurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly JsonFileStore<PurchaseOrder> _store = new("purchase-orders.json");
    private readonly List<PurchaseOrder> _items; private int _nextId; private int _nextLineId;
    public JsonPurchaseOrderRepository() { _items = _store.Load(); _nextId = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1; _nextLineId = _items.SelectMany(x => x.Lines).Select(x => x.Id).DefaultIfEmpty(0).Max() + 1; }
    public IReadOnlyList<PurchaseOrder> GetAll() => _items.AsReadOnly();
    public PurchaseOrder? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
    public void Add(PurchaseOrder order) { order.Id = _nextId++; foreach (var line in order.Lines) line.Id = _nextLineId++; _items.Add(order); _store.Save(_items); }
    public void Update(PurchaseOrder order) { int i = _items.FindIndex(x => x.Id == order.Id); if (i < 0) throw new InvalidOperationException("Commande introuvable."); _items[i] = order; _store.Save(_items); }
}
