using System.Net.Mail;
using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;

namespace Module04_Fournisseurs_Achats_API_NET10.Services;

/// <summary>Implémentation de l'API métier ISupplierService.</summary>
public sealed class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;
    public SupplierService(ISupplierRepository repository) => _repository = repository;

    public Supplier Add(string name, string phone, string email, string address, string paymentTerms)
    {
        Validate(name, phone, email, address, paymentTerms);
        if (_repository.GetAll().Any(s => s.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new GestionException("Un fournisseur portant ce nom existe déjà.");

        var supplier = new Supplier
        {
            Name = name.Trim(), Phone = phone.Trim(), Email = email.Trim(),
            Address = address.Trim(), PaymentTerms = paymentTerms.Trim(), IsActive = true
        };
        _repository.Add(supplier);
        return supplier;
    }

    public IReadOnlyList<Supplier> GetAll() => _repository.GetAll();

    public Supplier GetById(int id) =>
        _repository.GetById(id) ?? throw new GestionException($"Fournisseur #{id} introuvable.");

    public IReadOnlyList<Supplier> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return GetAll();
        string term = keyword.Trim();
        return _repository.GetAll().Where(supplier => supplier.IsActive &&
            (supplier.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
             supplier.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
             supplier.Phone.Contains(term, StringComparison.OrdinalIgnoreCase))).ToList();
    }

    public void Update(int id, string name, string phone, string email, string address, string paymentTerms)
    {
        Supplier supplier = GetById(id);
        Validate(name, phone, email, address, paymentTerms);
        if (_repository.GetAll().Any(s => s.Id != id && s.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new GestionException("Un autre fournisseur possède déjà ce nom.");

        supplier.Name = name.Trim(); supplier.Phone = phone.Trim(); supplier.Email = email.Trim();
        supplier.Address = address.Trim(); supplier.PaymentTerms = paymentTerms.Trim();
        _repository.Update(supplier);
    }

    public void Deactivate(int id)
    {
        Supplier supplier = GetById(id);
        supplier.IsActive = false;
        _repository.Update(supplier);
    }

    private static void Validate(string name, string phone, string email, string address, string paymentTerms)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new GestionException("Le nom du fournisseur est obligatoire.");
        if (string.IsNullOrWhiteSpace(phone)) throw new GestionException("Le téléphone est obligatoire.");
        if (string.IsNullOrWhiteSpace(address)) throw new GestionException("L'adresse est obligatoire.");
        if (string.IsNullOrWhiteSpace(paymentTerms)) throw new GestionException("Les conditions de paiement sont obligatoires.");
        try { _ = new MailAddress(email); }
        catch { throw new GestionException("L'adresse e-mail n'est pas valide."); }
    }
}
