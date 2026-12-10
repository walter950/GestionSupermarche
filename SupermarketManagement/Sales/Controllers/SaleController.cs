using SupermarketManagement.Core;
using SupermarketManagement.Customers.Services.Interfaces;
using SupermarketManagement.Products.Services.Interfaces;
using SupermarketManagement.Sales.Models;
using SupermarketManagement.Sales.Services.Interfaces;
using SupermarketManagement.Sales.Views;

namespace SupermarketManagement.Sales.Controllers;

public class SaleController
{
    private readonly ISaleService _service;
    private readonly IProductService _products;
    private readonly ICustomerService _customers;
    private readonly SaleView _view;

    public SaleController(ISaleService service, IProductService products, ICustomerService customers, SaleView view)
    { _service = service; _products = products; _customers = customers; _view = view; }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            _view.ShowMenu();
            int choice = InputHelper.ReadInt("Votre choix : ", 0, 5);
            try
            {
                switch (choice)
                {
                    case 1: CreateSale(); break;
                    case 2: _view.DisplaySales(_service.GetAll()); break;
                    case 3:
                        int searchId = InputHelper.ReadInt("ID vente : ", 1);
                        var found = _service.GetById(searchId);
                        if (found is null) Console.WriteLine("Vente introuvable."); else _view.PrintTicket(found);
                        break;
                    case 4:
                        _service.CancelSale(InputHelper.ReadInt("ID de la vente à annuler : ", 1));
                        Console.WriteLine("Vente annulée et stock restauré."); break;
                    case 5:
                        int ticketId = InputHelper.ReadInt("ID vente : ", 1);
                        var sale = _service.GetById(ticketId) ?? throw new GestionException("Vente introuvable.");
                        _view.PrintTicket(sale); break;
                    case 0: running = false; break;
                }
            }
            catch (GestionException ex) { Console.WriteLine($"Erreur : {ex.Message}"); }
            if (running) InputHelper.Pause();
        }
    }

    private void CreateSale()
    {
        _view.DisplayProducts(_products.GetAll());
        var cart = new List<SaleLineRequest>();
        Console.WriteLine("Ajoutez des produits au panier. Saisissez 0 comme ID pour terminer.");
        while (true)
        {
            int productId = InputHelper.ReadInt("ID produit (0 = terminer) : ", 0);
            if (productId == 0) break;
            int quantity = InputHelper.ReadInt("Quantité : ", 1);
            cart.Add(new SaleLineRequest(productId, quantity));
        }
        if (cart.Count == 0) throw new GestionException("Le panier est vide.");

        int? customerId = null;
        if (InputHelper.ReadYesNo("Associer un client à cette vente ?"))
        {
            foreach (var c in _customers.GetAll()) Console.WriteLine($"{c.Id}. {c.FullName} ({c.Points} points)");
            customerId = InputHelper.ReadInt("ID client : ", 1);
        }
        decimal discount = InputHelper.ReadDecimal("Remise en pourcentage (0 si aucune) : ", 0, 100);
        // Estimation du total pour guider la saisie des paiements. Le service recalcule et contrôle le montant définitif.
        decimal subTotal = cart.Sum(item => (_products.GetById(item.ProductId)?.SellingPrice ?? 0m) * item.Quantity);
        decimal total = Math.Round(subTotal - Math.Round(subTotal * discount / 100m, 0), 0);
        Console.WriteLine($"Total à payer : {total:N0} FCFA\n1. Espèces\n2. Mobile Money\n3. Paiement mixte");
        int mode = InputHelper.ReadInt("Mode de paiement : ", 1, 3);
        var payments = new List<Payment>();
        if (mode == 1) payments.Add(new Payment { Method = PaymentMethod.Cash, Amount = total });
        else if (mode == 2) payments.Add(new Payment { Method = PaymentMethod.MobileMoney, Amount = total });
        else
        {
            decimal cash = InputHelper.ReadDecimal("Montant en espèces : ", 0, total);
            decimal mobile = total - cash;
            if (cash > 0) payments.Add(new Payment { Method = PaymentMethod.Cash, Amount = cash });
            if (mobile > 0) payments.Add(new Payment { Method = PaymentMethod.MobileMoney, Amount = mobile });
        }
        Sale created = _service.CreateSale(cart, discount, payments, customerId);
        Console.WriteLine("Vente validée avec succès.");
        _view.PrintTicket(created);
    }
}
