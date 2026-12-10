using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Interfaces;

/// <summary>API métier pour gérer les fournisseurs.</summary>
public interface ISupplierService
{
    Supplier Add(string name, string phone, string email, string address, string paymentTerms);
    IReadOnlyList<Supplier> GetAll();
    Supplier GetById(int id);
    IReadOnlyList<Supplier> Search(string keyword);
    void Update(int id, string name, string phone, string email, string address, string paymentTerms);
    void Deactivate(int id);
}
