using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Interfaces;

/// <summary>API interne de stock. Le module 2 implémentera ce contrat dans l'application commune.</summary>
public interface IStockService
{
    void RegisterStockEntry(string productReference, int quantity, int purchaseOrderId, string description);
    StockLevel? GetStock(string productReference);
    IReadOnlyList<StockLevel> GetAllStock();
    IReadOnlyList<StockMovement> GetMovements();
}
