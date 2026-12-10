using SupermarketManagement.Customers.Models;
using SupermarketManagement.Products.Models;
using SupermarketManagement.Reports.Models;

namespace SupermarketManagement.Reports.Services.Interfaces;

public interface IReportService
{
    decimal GetRevenue(DateTime start, DateTime end);
    int GetSaleCount(DateTime start, DateTime end);
    IReadOnlyList<TopProductReport> GetTopSellingProducts(int count = 5);
    IReadOnlyList<Product> GetLowStockProducts();
    IReadOnlyList<Customer> GetLoyaltyRanking();
}
