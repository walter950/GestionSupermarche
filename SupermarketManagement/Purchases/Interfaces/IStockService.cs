namespace SupermarketManagement.Purchases.Interfaces;

/// <summary>
/// Contrat repris du module 4 autonome. L'adaptateur intégré transmet les réceptions
/// au ProductService partagé du membre 2, qui augmente le stock et journalise Entry.
/// </summary>
public interface IStockService
{
    void RegisterStockEntry(string productReference, int quantity, int purchaseOrderId, string description);
    void DisplayStock();
}
