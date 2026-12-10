using SupermarketManagement.Core;
using SupermarketManagement.Products.Models;

namespace SupermarketManagement.Products.Views;

public class ProductView
{
    public void ShowMenu()
    {
        Console.WriteLine("\n===== GESTION DES PRODUITS ET DU STOCK =====");
        Console.WriteLine("1. Ajouter un produit\n2. Lister les produits\n3. Rechercher un produit\n4. Modifier un produit\n5. Désactiver un produit\n6. Ajouter une catégorie\n7. Enregistrer un mouvement de stock\n8. Voir les alertes de stock faible\n9. Voir les produits à plus de 1 000 FCFA\n10. Historique des mouvements\n0. Retour");
    }

    public Product ReadProduct(IEnumerable<Category> categories, Product? existing = null)
    {
        Console.WriteLine("\nCatégories disponibles :");
        foreach (var category in categories) Console.WriteLine($"{category.Id}. {category.Name}");
        return new Product
        {
            Id = existing?.Id ?? 0,
            Name = InputHelper.ReadRequired("Nom : "),
            Barcode = InputHelper.ReadOptional("Code-barres (facultatif) : "),
            CategoryId = InputHelper.ReadInt("ID catégorie : ", 1),
            PurchasePrice = InputHelper.ReadDecimal("Prix d'achat : ", 0),
            SellingPrice = InputHelper.ReadDecimal("Prix de vente : ", 0),
            Quantity = existing?.Quantity ?? InputHelper.ReadInt("Quantité initiale : ", 0),
            MinimumStock = InputHelper.ReadInt("Seuil d'alerte : ", 0),
            IsActive = true
        };
    }

    public void DisplayProducts(IEnumerable<Product> products)
    {
        Console.WriteLine("\nID | Produit | Catégorie | Achat | Vente | Stock | Seuil");
        foreach (var p in products)
            Console.WriteLine($"{p.Id} | {p.Name} | {p.CategoryName} | {p.PurchasePrice:N0} | {p.SellingPrice:N0} | {p.Quantity} | {p.MinimumStock}");
    }

    public void DisplayMovements(IEnumerable<StockMovement> movements)
    {
        Console.WriteLine("\nID | Date | Produit | Type | Quantité | Motif");
        foreach (var m in movements) Console.WriteLine($"{m.Id} | {m.Date:g} | {m.ProductName} | {m.Type} | {m.Quantity} | {m.Reason}");
    }
}
