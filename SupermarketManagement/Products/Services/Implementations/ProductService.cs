using SupermarketManagement.Core;
using SupermarketManagement.Products.Models;
using SupermarketManagement.Products.Repositories.Interfaces;
using SupermarketManagement.Products.Services.Interfaces;

namespace SupermarketManagement.Products.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    public ProductService(IProductRepository repository) => _repository = repository;

    public IReadOnlyList<Product> GetAll() => _repository.GetAll().Where(p => p.IsActive).ToList();
    public Product? GetById(int id) => _repository.GetById(id);
    public IReadOnlyList<Product> Search(string keyword) => _repository.GetAll()
        .Where(p => p.IsActive && (p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || (!string.IsNullOrWhiteSpace(p.Barcode) && p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase))))
        .ToList();

    // Lambda obligatoire n°1 : filtre les produits dont le prix dépasse 1 000 FCFA.
    public IReadOnlyList<Product> GetExpensiveProducts() => _repository.GetAll()
        .Where(p => p.IsActive && p.SellingPrice > 1000m).ToList();

    public IReadOnlyList<Product> GetLowStockProducts() => _repository.GetAll()
        .Where(p => p.IsActive && p.Quantity <= p.MinimumStock).ToList();
    public IReadOnlyList<Category> GetCategories() => _repository.GetCategories();

    public Category AddCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new GestionException("Le nom de la catégorie est obligatoire.");
        if (_repository.GetCategories().Any(c => c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new GestionException("Cette catégorie existe déjà.");
        return _repository.AddCategory(new Category { Name = name.Trim() });
    }

    public Product AddProduct(Product product)
    {
        ValidateProduct(product);
        if (!string.IsNullOrWhiteSpace(product.Barcode)
            && _repository.GetAll().Any(p => p.Barcode == product.Barcode.Trim()))
            throw new GestionException("Ce code-barres est déjà utilisé.");
        Category? category = _repository.GetCategories().FirstOrDefault(c => c.Id == product.CategoryId);
        if (category is null) throw new GestionException("Catégorie introuvable.");
        product.Name = product.Name.Trim(); product.Barcode = string.IsNullOrWhiteSpace(product.Barcode) ? null : product.Barcode.Trim();
        product.CategoryName = category.Name;
        Product saved = _repository.Add(product);
        if (saved.Quantity > 0) _repository.AddMovement(new StockMovement { ProductId = saved.Id, ProductName = saved.Name, Type = StockMovementType.Entry, Quantity = saved.Quantity, Reason = "Stock initial" });
        return saved;
    }

    public void UpdateProduct(Product product)
    {
        if (_repository.GetById(product.Id) is null) throw new GestionException("Produit introuvable.");
        ValidateProduct(product);
        if (!string.IsNullOrWhiteSpace(product.Barcode)
            && _repository.GetAll().Any(p => p.Id != product.Id && p.Barcode == product.Barcode.Trim()))
            throw new GestionException("Ce code-barres appartient déjà à un autre produit.");
        Category? category = _repository.GetCategories().FirstOrDefault(c => c.Id == product.CategoryId);
        if (category is null) throw new GestionException("Catégorie introuvable.");
        product.CategoryName = category.Name;
        _repository.Update(product);
    }

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name)) throw new GestionException("Le nom du produit est obligatoire.");
        if (product.PurchasePrice < 0 || product.SellingPrice < 0) throw new GestionException("Les prix ne peuvent pas être négatifs.");
        if (product.SellingPrice < product.PurchasePrice) throw new GestionException("Le prix de vente ne doit pas être inférieur au prix d'achat.");
        if (product.Quantity < 0 || product.MinimumStock < 0) throw new GestionException("Les quantités ne peuvent pas être négatives.");
    }

    public void DeactivateProduct(int id)
    {
        Product? product = _repository.GetById(id);
        if (product is null || !product.IsActive) throw new GestionException("Produit introuvable ou déjà désactivé.");
        _repository.Deactivate(id);
    }

    public void RegisterStockMovement(int productId, int quantity, StockMovementType type, string reason)
    {
        if (quantity <= 0) throw new GestionException("La quantité doit être supérieure à zéro.");
        Product? product = _repository.GetById(productId);
        if (product is null || !product.IsActive) throw new GestionException("Produit introuvable ou inactif.");
        if ((type == StockMovementType.Exit || type == StockMovementType.Loss) && product.Quantity < quantity)
            throw new GestionException($"Stock insuffisant. Disponible : {product.Quantity}.");
        product.Quantity += type == StockMovementType.Entry ? quantity : -quantity;
        _repository.AddMovement(new StockMovement { ProductId = product.Id, ProductName = product.Name, Type = type, Quantity = quantity, Reason = reason.Trim() });
    }

    public IReadOnlyList<StockMovement> GetMovements() => _repository.GetMovements();
}
