using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Repositories;

/// <summary>Implémentation en mémoire de IPurchaseOrderRepository.</summary>
public sealed class PurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly List<PurchaseOrder> _orders = new();
    private int _nextOrderId = 1;
    private int _nextLineId = 1;

    public IReadOnlyList<PurchaseOrder> GetAll() => _orders.AsReadOnly();
    public PurchaseOrder? GetById(int id) => _orders.FirstOrDefault(order => order.Id == id);

    public void Add(PurchaseOrder order)
    {
        order.Id = _nextOrderId++;
        foreach (PurchaseLine line in order.Lines) line.Id = _nextLineId++;
        _orders.Add(order);
    }

    public void Update(PurchaseOrder order)
    {
        if (!_orders.Any(item => item.Id == order.Id))
            throw new InvalidOperationException("Commande absente du repository.");
        // Les commandes stockées sont des objets mutables partagés en mémoire.
    }
}
