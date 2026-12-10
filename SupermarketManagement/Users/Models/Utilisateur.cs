using SupermarketManagement.Models;

namespace SupermarketManagement.Users.Models;

public class Utilisateur
{
    public int Id { get; set; }
    public string NomComplet { get; set; } = string.Empty;
    public string NomUtilisateur { get; set; } = string.Empty;
    public string SaltMotDePasse { get; set; } = string.Empty;
    public string HashMotDePasse { get; set; } = string.Empty;
    public RoleUtilisateur Role { get; set; }
    public bool EstActif { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.Now;
}
