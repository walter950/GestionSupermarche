namespace SupermarketManagement.Purchases.Models;

/// <summary>
/// Représentation légère d'un produit du membre 2, utilisée par le module achats.
/// La référence affichée est l'identifiant unique du produit dans le catalogue partagé.
/// </summary>
public class ProductInfo
{
    public string Reference { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public int CurrentStock { get; set; }
}
