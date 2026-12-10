using SupermarketManagement.Core;
using SupermarketManagement.Products.Models;
using SupermarketManagement.Sales.Models;

namespace SupermarketManagement.Sales.Views;

public class SaleView
{
    public void ShowMenu() => Console.WriteLine("\n===== CAISSE =====\n1. Nouvelle vente\n2. Historique des ventes\n3. Rechercher une vente\n4. Annuler une vente\n5. Afficher un ticket\n0. Retour");

    public void DisplayProducts(IEnumerable<Product> products)
    {
        Console.WriteLine("\nProduits disponibles :");
        foreach (var p in products) Console.WriteLine($"{p.Id}. {p.Name} | {p.SellingPrice:N0} FCFA | Stock : {p.Quantity}");
    }

    public void DisplaySales(IEnumerable<Sale> sales)
    {
        foreach (var s in sales) Console.WriteLine($"Vente #{s.Id} | {s.Date:g} | {s.CustomerName} | {s.Total:N0} FCFA | {(s.IsCancelled ? "ANNULÉE" : "VALIDÉE")}");
    }

    public void PrintTicket(Sale sale)
    {
        Console.WriteLine("\n========== TICKET DE CAISSE ==========");
        Console.WriteLine($"Vente : #{sale.Id}    Date : {sale.Date:g}\nClient : {sale.CustomerName}");
        foreach (var line in sale.Lines) Console.WriteLine($"{line.ProductName,-25} {line.Quantity,3} x {line.UnitPrice,9:N0} = {line.LineTotal,10:N0}");
        Console.WriteLine($"Sous-total : {sale.SubTotal:N0} FCFA\nRemise ({sale.DiscountPercent:N0} %) : {sale.DiscountAmount:N0} FCFA\nTOTAL : {sale.Total:N0} FCFA");
        foreach (var payment in sale.Payments) Console.WriteLine($"Paiement {payment.Method} : {payment.Amount:N0} FCFA");
        Console.WriteLine(sale.IsCancelled ? "*** VENTE ANNULÉE ***" : "Merci pour votre achat !");
        Console.WriteLine("======================================");
    }
}
