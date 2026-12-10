using SupermarketManagement.Customers.Models;
using SupermarketManagement.Customers.Services.Interfaces;
using SupermarketManagement.Products.Models;
using SupermarketManagement.Products.Services.Interfaces;
using SupermarketManagement.Reports.Models;
using SupermarketManagement.Reports.Services.Interfaces;
using SupermarketManagement.Sales.Repositories.Interfaces;

namespace SupermarketManagement.Reports.Services.Implementations;

public class ReportService : IReportService
{
    private readonly ISaleRepository _sales;
    private readonly IProductService _products;
    private readonly ICustomerService _customers;
    public ReportService(ISaleRepository sales, IProductService products, ICustomerService customers)
    { _sales = sales; _products = products; _customers = customers; }

    public decimal GetRevenue(DateTime start, DateTime end) => _sales.GetAll()
        .Where(s => !s.IsCancelled && s.Date >= start && s.Date < end).Sum(s => s.Total);
    public int GetSaleCount(DateTime start, DateTime end) => _sales.GetAll()
        .Count(s => !s.IsCancelled && s.Date >= start && s.Date < end);
    public IReadOnlyList<TopProductReport> GetTopSellingProducts(int count = 5) => _sales.GetAll()
        .Where(s => !s.IsCancelled)
        .SelectMany(s => s.Lines)
        .GroupBy(line => new { line.ProductId, line.ProductName })
        .Select(group => new TopProductReport(group.Key.ProductId, group.Key.ProductName, group.Sum(line => line.Quantity)))
        .OrderByDescending(item => item.QuantitySold).Take(count).ToList();
    public IReadOnlyList<Product> GetLowStockProducts() => _products.GetLowStockProducts();
    public IReadOnlyList<Customer> GetLoyaltyRanking() => _customers.GetLoyaltyRanking();
}
