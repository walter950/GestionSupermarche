using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Services;

/// <summary>Implémentation de l'API métier IPurchaseService.</summary>
public sealed class PurchaseService : IPurchaseService
{
    private readonly IPurchaseOrderRepository _orders;
    private readonly ISupplierRepository _suppliers;
    private readonly IProductCatalog _products;
    private readonly IStockService _stock;
    private readonly decimal _vatRate;

    public PurchaseService(IPurchaseOrderRepository orders, ISupplierRepository suppliers,
        IProductCatalog products, IStockService stock, decimal vatRate)
    {
        if (vatRate < 0 || vatRate > 1) throw new ArgumentOutOfRangeException(nameof(vatRate));
        _orders = orders; _suppliers = suppliers; _products = products; _stock = stock; _vatRate = vatRate;
    }

    public PurchaseOrder Create(int supplierId, IReadOnlyList<PurchaseItemRequest> items)
    {
        Supplier supplier = _suppliers.GetById(supplierId)
            ?? throw new GestionException("Le fournisseur sélectionné n'existe pas.");
        if (!supplier.IsActive) throw new GestionException("Ce fournisseur est désactivé.");
        if (items.Count == 0) throw new GestionException("Une commande doit contenir au moins un produit.");

        var seenReferences = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var lines = new List<PurchaseLine>();
        foreach (PurchaseItemRequest item in items)
        {
            if (string.IsNullOrWhiteSpace(item.ProductReference)) throw new GestionException("Référence produit obligatoire.");
            if (item.Quantity <= 0) throw new GestionException("La quantité commandée doit être positive.");
            if (item.UnitPrice <= 0) throw new GestionException("Le prix unitaire doit être positif.");
            if (!seenReferences.Add(item.ProductReference.Trim()))
                throw new GestionException($"Le produit {item.ProductReference} est présent deux fois. Regroupez les quantités sur une seule ligne.");

            ProductInfo product = _products.FindByReference(item.ProductReference)
                ?? throw new GestionException($"Produit {item.ProductReference} introuvable ou inactif dans le catalogue.");
            lines.Add(new PurchaseLine
            {
                ProductReference = product.Reference, ProductName = product.Name,
                OrderedQuantity = item.Quantity, UnitPrice = item.UnitPrice
            });
        }

        var order = new PurchaseOrder
        {
            SupplierId = supplier.Id, SupplierName = supplier.Name,
            OrderDate = DateTime.Now, Lines = lines, VatRate = _vatRate,
            Status = PurchaseStatus.EnAttente
        };
        _orders.Add(order);
        return order;
    }

    public IReadOnlyList<PurchaseOrder> GetAll() => _orders.GetAll();

    public PurchaseOrder GetById(int id) =>
        _orders.GetById(id) ?? throw new GestionException($"Commande #{id} introuvable.");

    public void Receive(int orderId, string productReference, int quantity)
    {
        if (quantity <= 0) throw new GestionException("La quantité reçue doit être positive.");
        PurchaseOrder order = GetById(orderId);
        if (order.Status == PurchaseStatus.Annulee) throw new GestionException("Une commande annulée ne peut pas être réceptionnée.");
        if (order.Status == PurchaseStatus.Recue) throw new GestionException("Cette commande est déjà entièrement réceptionnée.");

        PurchaseLine line = order.Lines.FirstOrDefault(item =>
            item.ProductReference.Equals(productReference.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new GestionException("Ce produit ne figure pas dans la commande.");
        if (quantity > line.RemainingQuantity)
            throw new GestionException($"Réception impossible : il reste {line.RemainingQuantity} unité(s) à recevoir.");

        // Appel de l'API du module Stock avant d'actualiser la quantité reçue de la commande.
        _stock.RegisterStockEntry(line.ProductReference, quantity, order.Id,
            $"Réception de la commande fournisseur #{order.Id}");

        line.ReceivedQuantity += quantity;
        order.Status = order.Lines.All(item => item.RemainingQuantity == 0)
            ? PurchaseStatus.Recue
            : PurchaseStatus.PartiellementRecue;
        _orders.Update(order);
    }

    public void Cancel(int orderId)
    {
        PurchaseOrder order = GetById(orderId);
        if (order.Status != PurchaseStatus.EnAttente || order.Lines.Any(line => line.ReceivedQuantity > 0))
            throw new GestionException("Seule une commande non réceptionnée peut être annulée.");
        order.Status = PurchaseStatus.Annulee;
        _orders.Update(order);
    }
}
