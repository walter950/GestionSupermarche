using SupermarketManagement.Sales.Models;

namespace SupermarketManagement.Sales.Services.Interfaces;

public interface ISaleService
{
    Sale CreateSale(IReadOnlyCollection<SaleLineRequest> lines, decimal discountPercent,
        IReadOnlyCollection<Payment> payments, int? customerId);
    void CancelSale(int saleId);
    IReadOnlyList<Sale> GetAll();
    Sale? GetById(int id);
}
