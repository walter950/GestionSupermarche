using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Data;

internal static class DemoRunner
{
    public static void ListApis()
    {
        Console.WriteLine("API INTERNES DISPONIBLES DANS LE MODULE 4");
        Console.WriteLine("1. IProductCatalog       : consulter les produits du membre 2");
        Console.WriteLine("2. IStockService         : enregistrer et consulter le stock");
        Console.WriteLine("3. ISupplierRepository   : persister les fournisseurs");
        Console.WriteLine("4. IPurchaseOrderRepository : persister les commandes");
        Console.WriteLine("5. ISupplierService      : règles métier des fournisseurs");
        Console.WriteLine("6. IPurchaseService      : créer et réceptionner les commandes");
        Console.WriteLine();
        Console.WriteLine("Il s'agit d'API internes C# (interfaces), pas d'API REST/HTTP.");
    }

    public static void Run(ISupplierService suppliers, IPurchaseService purchases, IStockService stock)
    {
        Console.WriteLine("========== TEST AUTOMATIQUE DES API DU MODULE 4 ==========");
        Supplier supplier = suppliers.Add("Fournisseur Démo API", "+237 699 000 111", "demo@fournisseur.cm",
            "Douala, Cameroun", "Paiement à 30 jours");
        Console.WriteLine($"[OK] ISupplierService : fournisseur #{supplier.Id} créé.");

        int before = stock.GetStock("P001")?.Quantity ?? 0;
        PurchaseOrder order = purchases.Create(supplier.Id, new List<PurchaseItemRequest>
        {
            new() { ProductReference = "P001", Quantity = 10, UnitPrice = 12000m },
            new() { ProductReference = "P002", Quantity = 5, UnitPrice = 1400m }
        });
        Console.WriteLine($"[OK] IPurchaseService : commande #{order.Id} créée avec {order.Lines.Count} lignes.");
        Console.WriteLine($"[INFO] Total HT : {order.TotalHT:N0} FCFA | TTC : {order.TotalTTC:N0} FCFA");
        int afterOrderCreation = stock.GetStock("P001")?.Quantity ?? 0;
        if (afterOrderCreation != before)
            throw new InvalidOperationException("Le stock ne doit pas augmenter à la simple création d'une commande.");
        Console.WriteLine("[OK] La création de commande ne modifie pas le stock.");

        purchases.Receive(order.Id, "P001", 4);
        int afterPartial = stock.GetStock("P001")?.Quantity ?? 0;
        Console.WriteLine($"[OK] IStockService : réception partielle de 4 unités. Stock : {before} -> {afterPartial}.");
        Console.WriteLine($"[INFO] Statut après réception partielle : {purchases.GetById(order.Id).Status}");

        purchases.Receive(order.Id, "P001", 6);
        purchases.Receive(order.Id, "P002", 5);
        int afterFinal = stock.GetStock("P001")?.Quantity ?? 0;
        PurchaseOrder finalOrder = purchases.GetById(order.Id);
        Console.WriteLine($"[OK] Réception complète. Stock P001 : {afterFinal}.");
        Console.WriteLine($"[OK] Statut final de la commande : {finalOrder.Status}.");
        Console.WriteLine($"[OK] Mouvements enregistrés : {stock.GetMovements().Count}.");

        if (afterFinal != before + 10 || finalOrder.Status != PurchaseStatus.Recue)
            throw new InvalidOperationException("Le test d'intégration des API a échoué.");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nSUCCÈS : les API du module 4 ont fonctionné dans le scénario de test.");
        Console.ResetColor();
    }
}
