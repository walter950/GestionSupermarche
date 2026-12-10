namespace Module04_Fournisseurs_Achats_API_NET10.Models;

/// <summary>Projection minimale du produit nécessaire au module Achats.</summary>
public sealed class ProductInfo
{
    public string Reference { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public bool IsActive { get; set; } = true;
}
