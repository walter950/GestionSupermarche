using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Interfaces;

/// <summary>API métier pour créer, consulter et réceptionner les commandes.</summary>
public interface IPurchaseService
{
    PurchaseOrder Create(int supplierId, IReadOnlyList<PurchaseItemRequest> items);
    IReadOnlyList<PurchaseOrder> GetAll();
    PurchaseOrder GetById(int id);
    void Receive(int orderId, string productReference, int quantity);
    void Cancel(int orderId);
}
