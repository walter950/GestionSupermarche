using SupermarketManagement.Users.Models;

namespace SupermarketManagement.Users.Repositories.Interfaces;

public interface IUserRepository
{
    IReadOnlyList<Utilisateur> GetAll();
    Utilisateur? GetByUsername(string username);
    Utilisateur? GetById(int id);
    void Add(Utilisateur user);
    void Update(Utilisateur user);
}
