using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;
using Module04_Fournisseurs_Achats_API_NET10.Views;

namespace Module04_Fournisseurs_Achats_API_NET10.Controllers;

/// <summary>Contrôleur MVC : reçoit les choix, appelle les services et sélectionne les vues.</summary>
public sealed class PurchaseController
{
    private readonly ISupplierService _suppliers;
    private readonly IPurchaseService _purchases;
    private readonly IProductCatalog _products;
    private readonly IStockService _stock;
    private readonly SupplierView _supplierView;
    private readonly PurchaseView _purchaseView;
    private readonly StockView _stockView;

    public PurchaseController(ISupplierService suppliers, IPurchaseService purchases,
        IProductCatalog products, IStockService stock,
        SupplierView supplierView, PurchaseView purchaseView, StockView stockView)
    {
        _suppliers = suppliers; _purchases = purchases; _products = products; _stock = stock;
        _supplierView = supplierView; _purchaseView = purchaseView; _stockView = stockView;
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("========== FOURNISSEURS ET COMMANDES ==========");
            Console.WriteLine("1. Ajouter un fournisseur");
            Console.WriteLine("2. Afficher les fournisseurs");
            Console.WriteLine("3. Rechercher un fournisseur");
            Console.WriteLine("4. Modifier un fournisseur");
            Console.WriteLine("5. Désactiver un fournisseur");
            Console.WriteLine("6. Créer une commande fournisseur");
            Console.WriteLine("7. Afficher les commandes");
            Console.WriteLine("8. Consulter une commande");
            Console.WriteLine("9. Réceptionner des marchandises");
            Console.WriteLine("10. Annuler une commande non réceptionnée");
            Console.WriteLine("0. Retour");
            int choice = ConsoleHelper.ReadMenuChoice();
            try
            {
                switch (choice)
                {
                    case 1: AddSupplier(); break;
                    case 2: _supplierView.Display(_suppliers.GetAll()); break;
                    case 3: _supplierView.Display(_suppliers.Search(_supplierView.ReadKeyword())); break;
                    case 4: UpdateSupplier(); break;
                    case 5: DeactivateSupplier(); break;
                    case 6: CreateOrder(); break;
                    case 7: _purchaseView.DisplayOrders(_purchases.GetAll()); break;
                    case 8: _purchaseView.Display(_purchases.GetById(_purchaseView.ReadOrderId())); break;
                    case 9: Receive(); break;
                    case 10: CancelOrder(); break;
                    case 0: running = false; continue;
                    default: ConsoleHelper.WriteWarning("Choix invalide."); break;
                }
            }
            catch (GestionException ex) { ConsoleHelper.WriteError($"Erreur métier : {ex.Message}"); }
            catch (Exception ex) { ConsoleHelper.WriteError($"Erreur inattendue : {ex.Message}"); }
            ConsoleHelper.Pause();
        }
    }

    public void ShowProducts()
    {
        Console.WriteLine("\n--- CATALOGUE (API IProductCatalog) ---");
        foreach (var product in _products.GetAll())
            Console.WriteLine($"{product.Reference} | {product.Name} | Achat indicatif {product.PurchasePrice:N0} FCFA");
    }

    public void ShowStock() => _stockView.DisplayLevels(_stock.GetAllStock());
    public void ShowMovements() => _stockView.DisplayMovements(_stock.GetMovements());

    private void AddSupplier()
    {
        SupplierInput input = _supplierView.ReadSupplier();
        var supplier = _suppliers.Add(input.Name, input.Phone, input.Email, input.Address, input.PaymentTerms);
        ConsoleHelper.WriteSuccess($"Fournisseur créé avec l'identifiant #{supplier.Id}.");
    }

    private void UpdateSupplier()
    {
        _supplierView.Display(_suppliers.GetAll());
        int id = _supplierView.ReadId();
        SupplierInput input = _supplierView.ReadSupplier();
        _suppliers.Update(id, input.Name, input.Phone, input.Email, input.Address, input.PaymentTerms);
        ConsoleHelper.WriteSuccess("Fournisseur modifié.");
    }

    private void DeactivateSupplier()
    {
        _supplierView.Display(_suppliers.GetAll());
        _suppliers.Deactivate(_supplierView.ReadId());
        ConsoleHelper.WriteSuccess("Fournisseur désactivé. Son historique est conservé.");
    }

    private void CreateOrder()
    {
        _supplierView.Display(_suppliers.GetAll());
        int supplierId = _supplierView.ReadId();
        List<PurchaseItemRequest> items = _purchaseView.ReadItems(_products.GetAll());
        var order = _purchases.Create(supplierId, items);
        _purchaseView.Display(order);
        ConsoleHelper.WriteSuccess("Commande créée avec succès.");
    }

    private void Receive()
    {
        int orderId = _purchaseView.ReadOrderId();
        _purchaseView.Display(_purchases.GetById(orderId));
        string reference = _purchaseView.ReadProductReference();
        int quantity = _purchaseView.ReadReceivedQuantity();
        _purchases.Receive(orderId, reference, quantity);
        ConsoleHelper.WriteSuccess("Réception enregistrée : l'API IStockService a ajouté le stock et créé un mouvement ENTREE.");
        _purchaseView.Display(_purchases.GetById(orderId));
    }

    private void CancelOrder()
    {
        int id = _purchaseView.ReadOrderId();
        _purchases.Cancel(id);
        ConsoleHelper.WriteSuccess("Commande annulée.");
    }
}
