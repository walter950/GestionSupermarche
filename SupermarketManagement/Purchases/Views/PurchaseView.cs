using SupermarketManagement.Purchases.Models;

namespace SupermarketManagement.Purchases.Views;

public class PurchaseView
{
    public List<(string Reference, int Quantity, decimal UnitPrice)> ReadLines(IEnumerable<ProductInfo> products)
    {
        var availableProducts = products.ToList();
        var items = new List<(string Reference, int Quantity, decimal UnitPrice)>();

        if (availableProducts.Count == 0)
        {
            Console.WriteLine("Aucun produit actif dans le catalogue. Ajoutez d'abord des produits dans le module du membre 2.");
            return items;
        }

        while (true)
        {
            DisplayProducts(availableProducts);
            Console.WriteLine("\n--- PRODUIT À COMMANDER ---");
            string reference = ConsoleInput.Required("Référence/ID produit (0 pour terminer)");
            if (reference == "0") return items;

            int quantity = ConsoleInput.Int("Quantité commandée");
            decimal unitPrice = ConsoleInput.Money("Prix unitaire HT en FCFA");
            items.Add((reference, quantity, unitPrice));

            Console.Write("\n1. Ajouter un autre produit\n2. Enregistrer la commande\n0. Annuler\nVotre choix : ");
            string? choice = Console.ReadLine();
            if (choice == "0") return [];
            if (choice == "2") return items;
        }
    }

    public void DisplayProducts(IEnumerable<ProductInfo> products)
    {
        Console.WriteLine("\n========== CATALOGUE PARTAGÉ — MEMBRE 2 ==========");
        Console.WriteLine("ID/RÉFÉRENCE | PRODUIT | PRIX D'ACHAT HT | STOCK ACTUEL");
        foreach (var product in products)
            Console.WriteLine($"{product.Reference} | {product.Name} | {product.PurchasePrice:N0} FCFA | {product.CurrentStock}");
    }

    public int OrderId() => ConsoleInput.Int("Numéro de commande");
    public string ProductReference() => ConsoleInput.Required("Référence/ID du produit reçu");
    public int ReceivedQuantity() => ConsoleInput.Int("Quantité reçue");

    public void DisplayOrders(IEnumerable<PurchaseOrder> source)
    {
        var list = source.ToList();
        Console.WriteLine("\n========== HISTORIQUE DES COMMANDES ==========");
        if (list.Count == 0)
        {
            Console.WriteLine("Aucune commande enregistrée.");
            return;
        }

        foreach (var order in list)
            Console.WriteLine($"Commande #{order.Id} | {order.SupplierName} | {order.OrderDate:dd/MM/yyyy} | HT {order.TotalHT:N0} FCFA | TTC {order.TotalTTC:N0} FCFA | {order.Status}");
    }

    public void Display(PurchaseOrder order)
    {
        Console.WriteLine($"\n================ COMMANDE #{order.Id} ================");
        Console.WriteLine($"Fournisseur : {order.SupplierName}");
        Console.WriteLine($"Date : {order.OrderDate:dd/MM/yyyy HH:mm}");
        Console.WriteLine("Réf./ID | Produit | Qté commandée | Qté reçue | Reste | PU HT | Total HT");

        foreach (var line in order.Lines)
            Console.WriteLine($"{line.ProductReference} | {line.ProductName} | {line.OrderedQuantity} | {line.ReceivedQuantity} | {line.RemainingQuantity} | {line.UnitPrice:N0} | {line.LineTotal:N0}");

        Console.WriteLine($"TOTAL HT : {order.TotalHT:N0} FCFA");
        Console.WriteLine($"TOTAL TTC : {order.TotalTTC:N0} FCFA");
        Console.WriteLine($"STATUT : {order.Status}");
        Console.WriteLine("====================================================");
    }
}
