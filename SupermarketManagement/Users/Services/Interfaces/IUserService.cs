using SupermarketManagement.Models;
using SupermarketManagement.Users.Models;

namespace SupermarketManagement.Users.Services.Interfaces;

public interface IUserService
{
    Utilisateur? Authenticate(string username, string password);
    Utilisateur CreateUser(string fullName, string username, string password, RoleUtilisateur role);
    IReadOnlyList<Utilisateur> GetAll();
}
