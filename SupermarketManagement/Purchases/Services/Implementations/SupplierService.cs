using System.Net.Mail;
using SupermarketManagement.Core;
using SupermarketManagement.Purchases.Interfaces;
using SupermarketManagement.Purchases.Repositories.Interfaces;
using SupermarketManagement.Purchases.Models;
namespace SupermarketManagement.Purchases.Services.Implementations;
public class SupplierService(ISupplierRepository repository) : ISupplierService
{
    public Supplier Add(string name, string phone, string email, string address, string paymentTerms)
    {
        Validate(name, phone, email, address, paymentTerms);
        if (repository.GetAll().Any(x => x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new GestionException("Un fournisseur portant ce nom existe déjà.");
        var item = new Supplier { Name=name.Trim(), Phone=phone.Trim(), Email=email.Trim(), Address=address.Trim(), PaymentTerms=paymentTerms.Trim() };
        repository.Add(item); return item;
    }
    public IReadOnlyList<Supplier> GetAll() => repository.GetAll();
    public Supplier GetById(int id) => repository.GetById(id) ?? throw new GestionException($"Fournisseur #{id} introuvable.");
    public IReadOnlyList<Supplier> Search(string keyword) => string.IsNullOrWhiteSpace(keyword) ? GetAll() :
        repository.GetAll().Where(x => x.Name.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase) || x.Email.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
    public void Update(int id, string name, string phone, string email, string address, string paymentTerms)
    {
        var item = GetById(id); Validate(name, phone, email, address, paymentTerms);
        if (repository.GetAll().Any(x => x.Id != id && x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new GestionException("Un autre fournisseur possède déjà ce nom.");
        item.Name=name.Trim(); item.Phone=phone.Trim(); item.Email=email.Trim(); item.Address=address.Trim(); item.PaymentTerms=paymentTerms.Trim(); repository.Update(item);
    }
    private static void Validate(string name, string phone, string email, string address, string terms)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(terms))
            throw new GestionException("Tous les champs sont obligatoires.");
        try { _ = new MailAddress(email); } catch { throw new GestionException("Adresse e-mail invalide."); }
    }
}
