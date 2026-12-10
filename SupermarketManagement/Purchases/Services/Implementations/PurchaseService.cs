using SupermarketManagement.Core;
using SupermarketManagement.Purchases.Interfaces;
using SupermarketManagement.Purchases.Repositories.Interfaces;
using SupermarketManagement.Purchases.Models;
namespace SupermarketManagement.Purchases.Services.Implementations;
public class PurchaseService(IPurchaseOrderRepository orders, ISupplierRepository suppliers, IProductCatalog products, IStockService stock) : IPurchaseService
{
    private const decimal VatRate = 0.1925m; // TVA de démonstration : 19,25 %, ajustable selon le barème retenu.
    public PurchaseOrder Create(int supplierId, IReadOnlyList<(string Reference, int Quantity, decimal UnitPrice)> items)
    {
        var supplier = suppliers.GetById(supplierId) ?? throw new GestionException("Fournisseur inexistant.");
        if (items.Count == 0) throw new GestionException("Une commande doit contenir au moins un produit.");
        var lines = new List<PurchaseLine>();
        foreach (var item in items)
        {
            if (item.Quantity <= 0 || item.UnitPrice <= 0) throw new GestionException("Quantité et prix unitaire doivent être positifs.");
            var product = products.FindByReference(item.Reference) ?? throw new GestionException($"Produit {item.Reference} introuvable.");
            lines.Add(new PurchaseLine { ProductReference=product.Reference, ProductName=product.Name, OrderedQuantity=item.Quantity, UnitPrice=item.UnitPrice });
        }
        var order = new PurchaseOrder { SupplierId=supplier.Id, SupplierName=supplier.Name, Lines=lines };
        order.TotalTTC = Math.Round(order.TotalHT * (1 + VatRate), 0, MidpointRounding.AwayFromZero);
        orders.Add(order); return order;
    }
    public IReadOnlyList<PurchaseOrder> GetAll() => orders.GetAll();
    public PurchaseOrder GetById(int id) => orders.GetById(id) ?? throw new GestionException($"Commande #{id} introuvable.");
    public void Receive(int orderId, string productReference, int quantity)
    {
        if (quantity <= 0) throw new GestionException("La quantité reçue doit être positive.");
        var order = GetById(orderId);
        var line = order.Lines.FirstOrDefault(x => x.ProductReference.Equals(productReference.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new GestionException("Ce produit ne figure pas dans cette commande.");
        if (quantity > line.RemainingQuantity) throw new GestionException($"Quantité excessive. Il reste {line.RemainingQuantity} unité(s) à recevoir.");
        // Le stock est modifié par le module du membre 2 via ce contrat.
        stock.RegisterStockEntry(line.ProductReference, quantity, order.Id, $"Réception commande fournisseur #{order.Id}");
        line.ReceivedQuantity += quantity;
        order.Status = order.Lines.All(x => x.RemainingQuantity == 0) ? PurchaseStatus.Recue :
            order.Lines.Any(x => x.ReceivedQuantity > 0) ? PurchaseStatus.PartiellementRecue : PurchaseStatus.EnAttente;
        orders.Update(order);
    }
}
