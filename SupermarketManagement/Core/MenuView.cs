using SupermarketManagement.Models;
using SupermarketManagement.Users.Models;

namespace SupermarketManagement.Core;

public class MenuView
{
    public void ShowWelcome() { Console.WriteLine("============================================"); Console.WriteLine("  SUPERMARKET MANAGEMENT - GESTION MAGASIN"); Console.WriteLine("============================================"); }
    public void ShowMainMenu(Utilisateur user)
    {
        Console.WriteLine($"\nUtilisateur : {user.NomComplet} | Rôle : {user.Role}");
        Console.WriteLine("1. Produits et stock\n2. Ventes et caisse\n3. Fournisseurs et achats\n4. Clients et fidélité\n5. Historique d'achat d'un client\n6. Rapports et statistiques");
        if (user.Role == RoleUtilisateur.Administrateur) Console.WriteLine("7. Gestion des utilisateurs");
        Console.WriteLine("0. Déconnexion / Quitter");
    }
}
