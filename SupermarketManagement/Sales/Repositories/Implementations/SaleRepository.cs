using SupermarketManagement.Core;
using SupermarketManagement.Sales.Models;
using SupermarketManagement.Sales.Repositories.Interfaces;
namespace SupermarketManagement.Sales.Repositories.Implementations;
public class SaleRepository : ISaleRepository
{
 private readonly JsonFileStore<Sale> _store=new("sales.json"); private readonly List<Sale> _sales; private int _nextId;
 public SaleRepository(){_sales=_store.Load();_nextId=_sales.Select(x=>x.Id).DefaultIfEmpty(0).Max()+1;}
 public IReadOnlyList<Sale> GetAll()=>_sales.AsReadOnly(); public Sale? GetById(int id)=>_sales.FirstOrDefault(s=>s.Id==id);
 public Sale Add(Sale sale){sale.Id=_nextId++;_sales.Add(sale);_store.Save(_sales);return sale;}
 public void Update(Sale sale){int i=_sales.FindIndex(x=>x.Id==sale.Id);if(i>=0){_sales[i]=sale;_store.Save(_sales);}}
}
