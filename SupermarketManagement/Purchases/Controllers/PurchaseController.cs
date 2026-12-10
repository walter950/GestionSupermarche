using SupermarketManagement.Core;
using SupermarketManagement.Purchases.Interfaces;
using SupermarketManagement.Purchases.Views;

namespace SupermarketManagement.Purchases.Controllers;

/// <summary>
/// Contrôleur adapté du module 4 autonome au projet partagé.
/// Il conserve les contrats ISupplierService, IPurchaseService et IStockService.
/// </summary>
public class PurchaseController
{
    private readonly ISupplierService _suppliers;
    private readonly IPurchaseService _purchases;
    private readonly IProductCatalog _products;
    private readonly IStockService _stock;
    private readonly SupplierView _supplierView;
    private readonly PurchaseView _purchaseView;

    public PurchaseController(
        ISupplierService suppliers,
        IPurchaseService purchases,
        IProductCatalog products,
        IStockService stock,
        SupplierView supplierView,
        PurchaseView purchaseView)
    {
        _suppliers = suppliers;
        _purchases = purchases;
        _products = products;
        _stock = stock;
        _supplierView = supplierView;
        _purchaseView = purchaseView;
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            _supplierView.Menu();
            try
            {
                switch (Console.ReadLine())
                {
                    case "1": AddSupplier(); break;
                    case "2": _supplierView.Display(_suppliers.GetAll()); break;
                    case "3": _supplierView.Display(_suppliers.Search(_supplierView.Keyword())); break;
                    case "4": UpdateSupplier(); break;
                    case "5": CreateOrder(); break;
                    case "6": _purchaseView.DisplayOrders(_purchases.GetAll()); break;
                    case "7": ConsultOrder(); break;
                    case "8": ReceiveOrder(); break;
                    case "9": _stock.DisplayStock(); break;
                    case "0": running = false; continue;
                    default: _supplierView.Message("Choix invalide."); break;
                }
            }
            catch (GestionException ex)
            {
                _supplierView.Message($"ERREUR : {ex.Message}");
            }
            catch (Exception ex)
            {
                _supplierView.Message($"ERREUR INATTENDUE : {ex.Message}");
            }

            if (running) SupermarketManagement.Core.InputHelper.Pause();
        }
    }

    private void AddSupplier()
    {
        var supplier = _supplierView.ReadSupplier();
        var created = _suppliers.Add(supplier.Name, supplier.Phone, supplier.Email, supplier.Address, supplier.Terms);
        _supplierView.Message($"Fournisseur enregistré. Identifiant : {created.Id}");
    }

    private void UpdateSupplier()
    {
        _supplierView.Display(_suppliers.GetAll());
        int id = _supplierView.ReadId();
        var supplier = _supplierView.ReadSupplier();
        _suppliers.Update(id, supplier.Name, supplier.Phone, supplier.Email, supplier.Address, supplier.Terms);
        _supplierView.Message("Fournisseur modifié avec succès.");
    }

    private void CreateOrder()
    {
        _supplierView.Display(_suppliers.GetAll());
        int supplierId = _supplierView.ReadId();
        var items = _purchaseView.ReadLines(_products.GetAll());
        if (items.Count == 0)
        {
            _supplierView.Message("Création annulée : aucune ligne ajoutée.");
            return;
        }

        var order = _purchases.Create(supplierId, items);
        _purchaseView.Display(order);
        _supplierView.Message("Commande enregistrée avec succès.");
    }

    private void ConsultOrder()
    {
        int orderId = _purchaseView.OrderId();
        _purchaseView.Display(_purchases.GetById(orderId));
    }

    private void ReceiveOrder()
    {
        int orderId = _purchaseView.OrderId();
        var order = _purchases.GetById(orderId);
        _purchaseView.Display(order);
        string reference = _purchaseView.ProductReference();
        int quantity = _purchaseView.ReceivedQuantity();

        _purchases.Receive(orderId, reference, quantity);
        _supplierView.Message("Réception enregistrée : le stock partagé a été augmenté et le mouvement ENTREE créé.");
        _purchaseView.Display(_purchases.GetById(orderId));
    }
}
