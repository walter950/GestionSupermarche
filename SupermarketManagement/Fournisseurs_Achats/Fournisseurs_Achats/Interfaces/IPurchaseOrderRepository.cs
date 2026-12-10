using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Interfaces;

/// <summary>API interne de persistance des commandes fournisseurs.</summary>
public interface IPurchaseOrderRepository
{
    IReadOnlyList<PurchaseOrder> GetAll();
    PurchaseOrder? GetById(int id);
    void Add(PurchaseOrder order);
    void Update(PurchaseOrder order);
}
