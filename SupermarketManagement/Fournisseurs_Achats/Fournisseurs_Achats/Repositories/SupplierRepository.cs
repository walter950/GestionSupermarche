using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Repositories;

/// <summary>Implémentation en mémoire de ISupplierRepository.</summary>
public sealed class SupplierRepository : ISupplierRepository
{
    private readonly List<Supplier> _suppliers = new();
    private int _nextId = 1;

    public IReadOnlyList<Supplier> GetAll() => _suppliers.AsReadOnly();
    public Supplier? GetById(int id) => _suppliers.FirstOrDefault(supplier => supplier.Id == id);

    public void Add(Supplier supplier)
    {
        supplier.Id = _nextId++;
        _suppliers.Add(supplier);
    }

    public void Update(Supplier supplier)
    {
        int index = _suppliers.FindIndex(item => item.Id == supplier.Id);
        if (index < 0) throw new InvalidOperationException("Fournisseur absent du repository.");
        _suppliers[index] = supplier;
    }
}
