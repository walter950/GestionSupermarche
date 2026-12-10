using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Views;

public sealed class StockView
{
    public void DisplayLevels(IEnumerable<StockLevel> levels)
    {
        Console.WriteLine("\n--- ÉTAT DU STOCK ---");
        foreach (StockLevel level in levels)
            Console.WriteLine($"{level.ProductReference} | {level.ProductName} | {level.Quantity} unité(s)");
    }

    public void DisplayMovements(IEnumerable<StockMovement> movements)
    {
        Console.WriteLine("\n--- MOUVEMENTS DE STOCK ---");
        List<StockMovement> list = movements.ToList();
        if (list.Count == 0) { Console.WriteLine("Aucun mouvement enregistré."); return; }
        foreach (StockMovement movement in list)
            Console.WriteLine($"#{movement.Id} | {movement.Date:dd/MM/yyyy HH:mm} | {movement.Type} | {movement.ProductReference} | {movement.Quantity} | Commande #{movement.PurchaseOrderId} | {movement.Description}");
    }
}
