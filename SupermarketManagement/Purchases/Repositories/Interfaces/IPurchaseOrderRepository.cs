using SupermarketManagement.Purchases.Models;
namespace SupermarketManagement.Purchases.Repositories.Interfaces;
public interface IPurchaseOrderRepository
{
    IReadOnlyList<PurchaseOrder> GetAll(); PurchaseOrder? GetById(int id); void Add(PurchaseOrder order); void Update(PurchaseOrder order);
}
