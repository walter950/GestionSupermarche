using SupermarketManagement.Customers.Controllers;
using SupermarketManagement.Products.Controllers;
using SupermarketManagement.Purchases.Controllers;
using SupermarketManagement.Reports.Controllers;
using SupermarketManagement.Sales.Controllers;
using SupermarketManagement.Users.Controllers;
using SupermarketManagement.Users.Models;
using SupermarketManagement.Models;

namespace SupermarketManagement.Core;

public class MenuPrincipal
{
    private readonly UserController _users;
    private readonly ProductController _products;
    private readonly SaleController _sales;
    private readonly PurchaseController _purchases;
    private readonly CustomerController _customers;
    private readonly ReportController _reports;
    private readonly MenuView _view;

    public MenuPrincipal(UserController users, ProductController products, SaleController sales,
        PurchaseController purchases, CustomerController customers, ReportController reports, MenuView view)
    {
        _users = users; _products = products; _sales = sales; _purchases = purchases;
        _customers = customers; _reports = reports; _view = view;
    }

    public void Run()
    {
        _view.ShowWelcome();
        while (true)
        {
            Console.WriteLine("\n--- CONNEXION ---");
            Utilisateur? user = _users.Login();
            if (user is null)
            {
                if (InputHelper.ReadYesNo("Voulez-vous fermer l'application ?")) break;
                continue;
            }
            bool connected = true;
            while (connected)
            {
                _view.ShowMainMenu(user);
                int choice = InputHelper.ReadInt("Votre choix : ", 0, user.Role == RoleUtilisateur.Administrateur ? 7 : 6);
                try
                {
                    switch (choice)
                    {
                        case 1 when user.Role is RoleUtilisateur.Administrateur or RoleUtilisateur.Gestionnaire: _products.Run(); break;
                        case 2 when user.Role is RoleUtilisateur.Administrateur or RoleUtilisateur.Gestionnaire or RoleUtilisateur.Caissier: _sales.Run(); break;
                        case 3 when user.Role is RoleUtilisateur.Administrateur or RoleUtilisateur.Gestionnaire: _purchases.Run(); break;
                        case 4 when user.Role is RoleUtilisateur.Administrateur or RoleUtilisateur.Gestionnaire or RoleUtilisateur.Caissier: _customers.Run(); break;
                        case 5 when user.Role is RoleUtilisateur.Administrateur or RoleUtilisateur.Gestionnaire or RoleUtilisateur.Caissier: _customers.ShowPurchaseHistory(); break;
                        case 6 when user.Role is RoleUtilisateur.Administrateur or RoleUtilisateur.Gestionnaire: _reports.Run(); break;
                        case 7 when user.Role == RoleUtilisateur.Administrateur: _users.ManageUsers(); break;
                        case 0: connected = false; break;
                        default: Console.WriteLine("Option indisponible pour votre rôle."); break;
                    }
                }
                catch (GestionException ex) { Console.WriteLine($"Erreur : {ex.Message}"); }
            }
            if (!InputHelper.ReadYesNo("Voulez-vous fermer l'application ?")) continue;
            break;
        }
        Console.WriteLine("Merci d'avoir utilisé Supermarket Management.");
    }
}
