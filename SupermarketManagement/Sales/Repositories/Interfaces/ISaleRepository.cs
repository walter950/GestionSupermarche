using SupermarketManagement.Sales.Models;

namespace SupermarketManagement.Sales.Repositories.Interfaces;

public interface ISaleRepository
{
    IReadOnlyList<Sale> GetAll();
    Sale? GetById(int id);
    Sale Add(Sale sale);
    void Update(Sale sale);
}
