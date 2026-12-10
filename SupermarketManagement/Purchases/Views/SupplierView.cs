using SupermarketManagement.Purchases.Models;
namespace SupermarketManagement.Purchases.Views;
public class SupplierView
{
    public void Menu()
    {
        Console.WriteLine("\n================================================"); Console.WriteLine("          FOURNISSEURS ET COMMANDES"); Console.WriteLine("================================================");
        Console.WriteLine("1. Ajouter un fournisseur\n2. Afficher les fournisseurs\n3. Rechercher un fournisseur\n4. Modifier un fournisseur\n5. Créer une commande\n6. Afficher les commandes\n7. Consulter une commande\n8. Réceptionner une commande\n9. Consulter le stock et les mouvements\n0. Retour au menu principal"); Console.Write("\nVotre choix : ");
    }
    public (string Name,string Phone,string Email,string Address,string Terms) ReadSupplier()
    {
        Console.WriteLine("\n========== INFORMATIONS FOURNISSEUR ==========");
        return (ConsoleInput.Required("Nom"),ConsoleInput.Required("Téléphone"),ConsoleInput.Required("Adresse e-mail"),ConsoleInput.Required("Adresse"),ConsoleInput.Required("Conditions de paiement"));
    }
    public int ReadId() => ConsoleInput.Int("Identifiant fournisseur");
    public string Keyword() => ConsoleInput.Required("Nom ou e-mail à rechercher");
    public void Display(IEnumerable<Supplier> source)
    {
        var list=source.ToList(); Console.WriteLine("\n========== LISTE DES FOURNISSEURS ==========");
        if(list.Count==0){Console.WriteLine("Aucun fournisseur enregistré.");return;}
        foreach(var s in list) { Console.WriteLine($"ID : {s.Id} | Nom : {s.Name}\nTéléphone : {s.Phone} | E-mail : {s.Email}\nAdresse : {s.Address}\nConditions de paiement : {s.PaymentTerms}\n--------------------------------------------"); }
    }
    public void Message(string text) => Console.WriteLine(text);
}
