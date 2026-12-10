using SupermarketManagement.Products.Models;
using SupermarketManagement.Reports.Models;
using SupermarketManagement.Customers.Models;

namespace SupermarketManagement.Reports.Views;

public class ReportView
{
    public void ShowMenu() => Console.WriteLine("\n===== RAPPORTS ET STATISTIQUES =====\n1. Chiffre d'affaires du jour\n2. Chiffre d'affaires de la semaine\n3. Chiffre d'affaires du mois\n4. Nombre de ventes du mois\n5. Produits les plus vendus\n6. Produits en stock faible\n7. Classement fidélité\n0. Retour");
    public void DisplayTopProducts(IEnumerable<TopProductReport> products)
    { Console.WriteLine("\nProduits les plus vendus :"); foreach (var p in products) Console.WriteLine($"{p.ProductName} : {p.QuantitySold} unité(s)"); }
    public void DisplayLowStock(IEnumerable<Product> products)
    { Console.WriteLine("\nAlertes de stock :"); foreach (var p in products) Console.WriteLine($"{p.Name} : {p.Quantity} (seuil : {p.MinimumStock})"); }
    public void DisplayCustomers(IEnumerable<Customer> customers)
    { foreach (var c in customers) Console.WriteLine($"{c.FullName} : {c.Points} points"); }
}
