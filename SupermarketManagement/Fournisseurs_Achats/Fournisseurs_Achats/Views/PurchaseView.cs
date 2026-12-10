using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Views;

public sealed class PurchaseView
{
    public List<PurchaseItemRequest> ReadItems(IReadOnlyList<ProductInfo> products)
    {
        Console.WriteLine("\n--- CATALOGUE DES PRODUITS ---");
        foreach (ProductInfo product in products)
            Console.WriteLine($"{product.Reference} | {product.Name} | Prix achat indicatif : {product.PurchasePrice:N0} FCFA");

        var items = new List<PurchaseItemRequest>();
        while (true)
        {
            Console.WriteLine("\n--- PRODUIT À AJOUTER À LA COMMANDE ---");
            string reference = ConsoleHelper.ReadRequired("Référence produit").ToUpperInvariant();
            int quantity = ConsoleHelper.ReadPositiveInt("Quantité commandée");
            decimal price = ConsoleHelper.ReadPositiveDecimal("Prix unitaire HT en FCFA");
            items.Add(new PurchaseItemRequest { ProductReference = reference, Quantity = quantity, UnitPrice = price });

            Console.Write("Ajouter un autre produit ? (O/N) : ");
            string? answer = Console.ReadLine();
            if (!string.Equals(answer, "O", StringComparison.OrdinalIgnoreCase)) break;
        }
        return items;
    }

    public int ReadOrderId() => ConsoleHelper.ReadPositiveInt("Numéro de commande");
    public string ReadProductReference() => ConsoleHelper.ReadRequired("Référence du produit réceptionné").ToUpperInvariant();
    public int ReadReceivedQuantity() => ConsoleHelper.ReadPositiveInt("Quantité réellement reçue");

    public void DisplayOrders(IEnumerable<PurchaseOrder> orders)
    {
        List<PurchaseOrder> list = orders.OrderByDescending(order => order.OrderDate).ToList();
        Console.WriteLine("\n--- HISTORIQUE DES COMMANDES ---");
        if (list.Count == 0) { Console.WriteLine("Aucune commande enregistrée."); return; }
        foreach (PurchaseOrder order in list)
            Console.WriteLine($"#{order.Id} | {order.SupplierName} | {order.OrderDate:dd/MM/yyyy HH:mm} | TTC {order.TotalTTC:N0} FCFA | {order.Status}");
    }

    public void Display(PurchaseOrder order)
    {
        Console.WriteLine($"\n========== COMMANDE #{order.Id} ==========");
        Console.WriteLine($"Fournisseur : {order.SupplierName} | Date : {order.OrderDate:dd/MM/yyyy HH:mm}");
        Console.WriteLine("Référence | Produit | Commandé | Reçu | Restant | PU HT | Total HT");
        foreach (PurchaseLine line in order.Lines)
            Console.WriteLine($"{line.ProductReference} | {line.ProductName} | {line.OrderedQuantity} | {line.ReceivedQuantity} | {line.RemainingQuantity} | {line.UnitPrice:N0} | {line.LineTotal:N0}");
        Console.WriteLine($"TOTAL HT : {order.TotalHT:N0} FCFA");
        Console.WriteLine($"TVA ({order.VatRate:P2}) : {order.TotalTVA:N0} FCFA");
        Console.WriteLine($"TOTAL TTC : {order.TotalTTC:N0} FCFA");
        Console.WriteLine($"STATUT : {order.Status}");
    }
}
