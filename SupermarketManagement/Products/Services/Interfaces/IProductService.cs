using SupermarketManagement.Products.Models;

namespace SupermarketManagement.Products.Services.Interfaces;

public interface IProductService
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(int id);
    IReadOnlyList<Product> Search(string keyword);
    IReadOnlyList<Product> GetExpensiveProducts();
    IReadOnlyList<Product> GetLowStockProducts();
    IReadOnlyList<Category> GetCategories();
    Category AddCategory(string name);
    Product AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeactivateProduct(int id);
    void RegisterStockMovement(int productId, int quantity, StockMovementType type, string reason);
    IReadOnlyList<StockMovement> GetMovements();
}
