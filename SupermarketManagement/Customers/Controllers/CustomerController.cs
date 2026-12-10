using SupermarketManagement.Core;
using SupermarketManagement.Customers.Services.Interfaces;
using SupermarketManagement.Customers.Views;
using SupermarketManagement.Sales.Repositories.Interfaces;

namespace SupermarketManagement.Customers.Controllers;

public class CustomerController
{
    private readonly ICustomerService _service;
    private readonly ISaleRepository _sales;
    private readonly CustomerView _view;
    public CustomerController(ICustomerService service, ISaleRepository sales, CustomerView view)
    { _service = service; _sales = sales; _view = view; }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            _view.ShowMenu(); int choice = InputHelper.ReadInt("Votre choix : ", 0, 6);
            try
            {
                switch (choice)
                {
                    case 1:
                        var customer = _service.Add(_view.ReadCustomer());
                        Console.WriteLine($"Client #{customer.Id} ajouté."); break;
                    case 2: _view.DisplayCustomers(_service.GetAll()); break;
                    case 3:
                        string keyword = InputHelper.ReadRequired("Nom ou téléphone : ");
                        _view.DisplayCustomers(_service.Search(keyword)); break;
                    case 4:
                        int id = InputHelper.ReadInt("ID client : ", 1);
                        var old = _service.GetById(id) ?? throw new GestionException("Client introuvable.");
                        _service.Update(_view.ReadCustomer(old)); Console.WriteLine("Client modifié."); break;
                    case 5: _service.Deactivate(InputHelper.ReadInt("ID client : ", 1)); Console.WriteLine("Client désactivé."); break;
                    case 6: _view.DisplayCustomers(_service.GetLoyaltyRanking()); break;
                    case 0: running = false; break;
                }
            }
            catch (GestionException ex) { Console.WriteLine($"Erreur : {ex.Message}"); }
            if (running) InputHelper.Pause();
        }
    }

    public void ShowPurchaseHistory()
    {
        _view.DisplayCustomers(_service.GetAll());
        int id = InputHelper.ReadInt("ID client : ", 1);
        if (_service.GetById(id) is null) throw new GestionException("Client introuvable.");
        var sales = _sales.GetAll().Where(s => s.CustomerId == id && !s.IsCancelled).ToList();
        Console.WriteLine($"Historique des achats du client #{id} :");
        foreach (var sale in sales) Console.WriteLine($"Vente #{sale.Id} | {sale.Date:g} | {sale.Total:N0} FCFA");
        Console.WriteLine($"Total dépensé : {sales.Sum(s => s.Total):N0} FCFA");
    }
}
