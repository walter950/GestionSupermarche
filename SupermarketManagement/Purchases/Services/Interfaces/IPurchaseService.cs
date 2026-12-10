using SupermarketManagement.Purchases.Models;
namespace SupermarketManagement.Purchases.Interfaces;
public interface IPurchaseService
{
    PurchaseOrder Create(int supplierId, IReadOnlyList<(string Reference, int Quantity, decimal UnitPrice)> items);
    IReadOnlyList<PurchaseOrder> GetAll(); PurchaseOrder GetById(int id); void Receive(int orderId, string productReference, int quantity);
}
