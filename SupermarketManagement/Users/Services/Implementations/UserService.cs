using SupermarketManagement.Core;
using SupermarketManagement.Models;
using SupermarketManagement.Users.Models;
using SupermarketManagement.Users.Repositories.Interfaces;
using SupermarketManagement.Users.Services.Interfaces;

namespace SupermarketManagement.Users.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
        EnsureDefaultAdministrator();
    }

    private void EnsureDefaultAdministrator()
    {
        Utilisateur? administrator = _repository.GetByUsername("admin");
        if (administrator is not null && PasswordHasher.VerifyPassword("admin123!", administrator.SaltMotDePasse, administrator.HashMotDePasse))
            return;

        var (salt, hash) = PasswordHasher.HashPassword("admin123!");
        if (administrator is null)
        {
            _repository.Add(new Utilisateur
            {
                NomComplet = "Administrateur principal",
                NomUtilisateur = "admin",
                SaltMotDePasse = salt,
                HashMotDePasse = hash,
                Role = RoleUtilisateur.Administrateur
            });
        }
        else
        {
            // Mise à niveau contrôlée du compte initial pour respecter les identifiants demandés.
            administrator.SaltMotDePasse = salt;
            administrator.HashMotDePasse = hash;
            administrator.Role = RoleUtilisateur.Administrateur;
            administrator.EstActif = true;
            _repository.Update(administrator);
        }
    }

    public Utilisateur? Authenticate(string username, string password)
    {
        Utilisateur? user = _repository.GetByUsername(username);
        if (user is null || !user.EstActif) return null;
        return PasswordHasher.VerifyPassword(password, user.SaltMotDePasse, user.HashMotDePasse)
            ? user : null;
    }

    public Utilisateur CreateUser(string fullName, string username, string password, RoleUtilisateur role)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new GestionException("Le nom complet est obligatoire.");
        if (string.IsNullOrWhiteSpace(username)) throw new GestionException("Le nom d'utilisateur est obligatoire.");
        if (password.Length < 6) throw new GestionException("Le mot de passe doit contenir au moins 6 caractères.");
        if (_repository.GetByUsername(username) is not null) throw new GestionException("Ce nom d'utilisateur existe déjà.");

        var (salt, hash) = PasswordHasher.HashPassword(password);
        var user = new Utilisateur
        {
            NomComplet = fullName.Trim(), NomUtilisateur = username.Trim(),
            SaltMotDePasse = salt, HashMotDePasse = hash, Role = role
        };
        _repository.Add(user);
        return user;
    }

    public IReadOnlyList<Utilisateur> GetAll() => _repository.GetAll();
}
