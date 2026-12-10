using SupermarketManagement.Core;
using SupermarketManagement.Users.Services.Interfaces;
using SupermarketManagement.Users.Views;
using SupermarketManagement.Users.Models;

namespace SupermarketManagement.Users.Controllers;

public class UserController
{
    private readonly IUserService _service;
    private readonly UserView _view;

    public UserController(IUserService service, UserView view) { _service = service; _view = view; }

    public Utilisateur? Login()
    {
        var credentials = _view.ReadCredentials();
        if (credentials is null) return null;
        var user = _service.Authenticate(credentials.Value.Username, credentials.Value.Password);
        if (user is null) Console.WriteLine("Identifiants incorrects ou compte désactivé.");
        else Console.WriteLine($"Bienvenue, {user.NomComplet} ({user.Role}).");
        return user;
    }

    public void ManageUsers()
    {
        Console.WriteLine("\n1. Créer un utilisateur\n2. Lister les utilisateurs\n0. Retour");
        int choice = InputHelper.ReadInt("Votre choix : ", 0, 2);
        try
        {
            if (choice == 1)
            {
                var data = _view.ReadNewUser();
                var user = _service.CreateUser(data.FullName, data.Username, data.Password, data.Role);
                Console.WriteLine($"Utilisateur #{user.Id} créé.");
            }
            else if (choice == 2) _view.DisplayUsers(_service.GetAll());
        }
        catch (GestionException ex) { Console.WriteLine($"Erreur : {ex.Message}"); }
    }
}
