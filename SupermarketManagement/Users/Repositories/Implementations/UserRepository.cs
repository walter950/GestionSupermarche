using SupermarketManagement.Core;
using SupermarketManagement.Users.Models;
using SupermarketManagement.Users.Repositories.Interfaces;
namespace SupermarketManagement.Users.Repositories.Implementations;
public class UserRepository : IUserRepository
{
 private readonly JsonFileStore<Utilisateur> _store=new("users.json"); private readonly List<Utilisateur> _users; private int _nextId;
 public UserRepository(){_users=_store.Load();_nextId=_users.Select(x=>x.Id).DefaultIfEmpty(0).Max()+1;}
 public IReadOnlyList<Utilisateur> GetAll()=>_users.AsReadOnly();
 public Utilisateur? GetByUsername(string username)=>_users.FirstOrDefault(u=>u.NomUtilisateur.Equals(username,StringComparison.OrdinalIgnoreCase));
 public Utilisateur? GetById(int id)=>_users.FirstOrDefault(u=>u.Id==id);
 public void Add(Utilisateur user){user.Id=_nextId++;_users.Add(user);_store.Save(_users);}
 public void Update(Utilisateur user){int i=_users.FindIndex(x=>x.Id==user.Id);if(i<0)throw new InvalidOperationException("Utilisateur introuvable.");_users[i]=user;_store.Save(_users);}
}
