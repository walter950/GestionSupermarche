using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Interfaces;

/// <summary>API interne de persistance des fournisseurs.</summary>
public interface ISupplierRepository
{
    IReadOnlyList<Supplier> GetAll();
    Supplier? GetById(int id);
    void Add(Supplier supplier);
    void Update(Supplier supplier);
}
