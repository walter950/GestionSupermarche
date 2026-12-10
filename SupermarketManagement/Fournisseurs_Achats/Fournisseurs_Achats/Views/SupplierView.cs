using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Views;

public sealed class SupplierView
{
    public void ShowMenu()
    {
        Console.WriteLine("\n========== FOURNISSEURS ==========");
        Console.WriteLine("1. Ajouter un fournisseur");
        Console.WriteLine("2. Afficher les fournisseurs");
        Console.WriteLine("3. Rechercher un fournisseur");
        Console.WriteLine("4. Modifier un fournisseur");
        Console.WriteLine("5. Désactiver un fournisseur");
        Console.WriteLine("0. Retour");
    }

    public SupplierInput ReadSupplier()
    {
        Console.WriteLine("\n--- Informations du fournisseur ---");
        return new SupplierInput(
            ConsoleHelper.ReadRequired("Nom"), ConsoleHelper.ReadRequired("Téléphone"),
            ConsoleHelper.ReadRequired("E-mail"), ConsoleHelper.ReadRequired("Adresse"),
            ConsoleHelper.ReadRequired("Conditions de paiement"));
    }

    public int ReadId() => ConsoleHelper.ReadPositiveInt("Identifiant fournisseur");
    public string ReadKeyword() => ConsoleHelper.ReadRequired("Mot-clé (nom, téléphone ou e-mail)");

    public void Display(IEnumerable<Supplier> suppliers)
    {
        List<Supplier> list = suppliers.ToList();
        Console.WriteLine("\n--- LISTE DES FOURNISSEURS ---");
        if (list.Count == 0) { Console.WriteLine("Aucun fournisseur trouvé."); return; }
        foreach (Supplier supplier in list)
            Console.WriteLine($"{supplier} | Adresse : {supplier.Address} | Paiement : {supplier.PaymentTerms}");
    }
}

public sealed record SupplierInput(string Name, string Phone, string Email, string Address, string PaymentTerms);
