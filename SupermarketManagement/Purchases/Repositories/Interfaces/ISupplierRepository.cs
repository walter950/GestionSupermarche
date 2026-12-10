using SupermarketManagement.Purchases.Models;
namespace SupermarketManagement.Purchases.Repositories.Interfaces;
public interface ISupplierRepository
{
    IReadOnlyList<Supplier> GetAll(); Supplier? GetById(int id); void Add(Supplier supplier); void Update(Supplier supplier);
}
