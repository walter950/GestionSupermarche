using SupermarketManagement.Core;
using SupermarketManagement.Customers.Models;

namespace SupermarketManagement.Customers.Views;

public class CustomerView
{
    public void ShowMenu() => Console.WriteLine("\n===== CLIENTS ET FIDÉLITÉ =====\n1. Ajouter un client\n2. Lister les clients\n3. Rechercher un client\n4. Modifier un client\n5. Désactiver un client\n6. Classement fidélité\n0. Retour");
    public Customer ReadCustomer(Customer? existing = null) => new()
    {
        Id = existing?.Id ?? 0,
        FullName = InputHelper.ReadRequired("Nom complet : "),
        Phone = InputHelper.ReadOptional("Téléphone : "),
        Email = InputHelper.ReadOptional("E-mail : "),
        LoyaltyAccount = existing?.LoyaltyAccount ?? new LoyaltyAccount()
    };
    public void DisplayCustomers(IEnumerable<Customer> customers)
    {
        foreach (var c in customers) Console.WriteLine($"{c.Id}. {c.FullName} | {c.Phone} | {c.Email} | {c.Points} points");
    }
}
