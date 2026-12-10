using SupermarketManagement.Products.Models;

namespace SupermarketManagement.Products.Repositories.Interfaces;

public interface IProductRepository
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(int id);
    IReadOnlyList<Category> GetCategories();
    Category AddCategory(Category category);
    Product Add(Product product);
    void Update(Product product);
    void Deactivate(int id);
    void AddMovement(StockMovement movement);
    IReadOnlyList<StockMovement> GetMovements();
}
