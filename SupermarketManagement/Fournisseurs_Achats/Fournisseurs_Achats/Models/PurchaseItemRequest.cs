namespace Module04_Fournisseurs_Achats_API_NET10.Models;

/// <summary>Données envoyées par le contrôleur au service lors de la création d'une commande.</summary>
public sealed class PurchaseItemRequest
{
    public string ProductReference { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
