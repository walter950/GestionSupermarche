using MySqlConnector;
using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;
namespace Module04_Fournisseurs_Achats_API_NET10.Data;
public sealed class MySqlProductCatalog : IProductCatalog
{
 public ProductInfo? FindByReference(string reference){using var c=MySqlConnectionFactory.Open(); using var q=new MySqlCommand("SELECT reference,designation,prix_achat,actif FROM produits WHERE reference=@r AND actif=1",c);q.Parameters.AddWithValue("@r",reference.Trim());using var r=q.ExecuteReader();return r.Read()?Map(r):null;}
 public IReadOnlyList<ProductInfo> GetAll(){using var c=MySqlConnectionFactory.Open();using var q=new MySqlCommand("SELECT reference,designation,prix_achat,actif FROM produits WHERE actif=1 ORDER BY designation",c);using var r=q.ExecuteReader();var a=new List<ProductInfo>();while(r.Read())a.Add(Map(r));return a;}
 private static ProductInfo Map(MySqlDataReader r)=>new(){Reference=r.GetString("reference"),Name=r.GetString("designation"),PurchasePrice=r.GetDecimal("prix_achat"),IsActive=r.GetBoolean("actif")};
}
