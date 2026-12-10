using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Data;

internal static class AppDataSeeder
{
    public static IReadOnlyList<ProductInfo> CreateProducts() => new List<ProductInfo>
    {
        new() { Reference = "P001", Name = "Riz parfumé 5 kg", PurchasePrice = 12000m },
        new() { Reference = "P002", Name = "Huile végétale 1 L", PurchasePrice = 1400m },
        new() { Reference = "P003", Name = "Sucre 1 kg", PurchasePrice = 850m },
        new() { Reference = "P004", Name = "Savon de ménage", PurchasePrice = 500m },
        new() { Reference = "P005", Name = "Lait en poudre 400 g", PurchasePrice = 2800m }
    };

    public static IReadOnlyList<StockLevel> CreateInitialStock() => new List<StockLevel>
    {
        new() { ProductReference = "P001", ProductName = "Riz parfumé 5 kg", Quantity = 20 },
        new() { ProductReference = "P002", ProductName = "Huile végétale 1 L", Quantity = 35 },
        new() { ProductReference = "P003", ProductName = "Sucre 1 kg", Quantity = 50 },
        new() { ProductReference = "P004", ProductName = "Savon de ménage", Quantity = 40 },
        new() { ProductReference = "P005", ProductName = "Lait en poudre 400 g", Quantity = 15 }
    };
}
