using SupermarketManagement.Purchases.Models;
namespace SupermarketManagement.Purchases.Interfaces;
public interface ISupplierService
{
    Supplier Add(string name, string phone, string email, string address, string paymentTerms);
    IReadOnlyList<Supplier> GetAll(); Supplier GetById(int id); IReadOnlyList<Supplier> Search(string keyword);
    void Update(int id, string name, string phone, string email, string address, string paymentTerms);
}
