namespace Module04_Fournisseurs_Achats_API_NET10.Models;

public sealed class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PaymentTerms { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public override string ToString() =>
        $"#{Id} | {Name} | Tél. {Phone} | {Email} | {(IsActive ? "Actif" : "Inactif")}";
}
