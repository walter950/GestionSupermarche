using SupermarketManagement.Core;
using SupermarketManagement.Models;
using SupermarketManagement.Users.Models;

namespace SupermarketManagement.Users.Views;

public class UserView
{
    public (string Username, string Password)? ReadCredentials()
    {
        Console.Write("Nom d'utilisateur (0 pour quitter) : ");
        string username = (Console.ReadLine() ?? string.Empty).Trim();
        if (username == "0") return null;
        Console.Write("Mot de passe : ");
        string password = Console.ReadLine() ?? string.Empty;
        return (username, password);
    }

    public (string FullName, string Username, string Password, RoleUtilisateur Role) ReadNewUser()
    {
        string fullName = InputHelper.ReadRequired("Nom complet : ");
        string username = InputHelper.ReadRequired("Nom d'utilisateur : ");
        string password = InputHelper.ReadRequired("Mot de passe (6 caractères minimum) : ");
        Console.WriteLine("1. Administrateur  2. Gestionnaire  3. Caissier");
        RoleUtilisateur role = (RoleUtilisateur)InputHelper.ReadInt("Rôle : ", 1, 3);
        return (fullName, username, password, role);
    }

    public void DisplayUsers(IEnumerable<Utilisateur> users)
    {
        Console.WriteLine("\n--- UTILISATEURS ---");
        foreach (var user in users)
            Console.WriteLine($"#{user.Id} | {user.NomComplet} | {user.NomUtilisateur} | {user.Role} | {(user.EstActif ? "Actif" : "Inactif")}");
    }
}
