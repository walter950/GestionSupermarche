using MySqlConnector;
using Module04_Fournisseurs_Achats_API_NET10.Core;
using Module04_Fournisseurs_Achats_API_NET10.Interfaces;
using Module04_Fournisseurs_Achats_API_NET10.Models;
namespace Module04_Fournisseurs_Achats_API_NET10.Repositories;
public sealed class MySqlSupplierRepository : ISupplierRepository
{
 public IReadOnlyList<Supplier> GetAll(){using var c=MySqlConnectionFactory.Open(); using var q=new MySqlCommand("SELECT id,nom,telephone,email,adresse,conditions_paiement FROM fournisseurs ORDER BY id",c); using var r=q.ExecuteReader(); var a=new List<Supplier>(); while(r.Read()) a.Add(Map(r)); return a;}
 public Supplier? GetById(int id){using var c=MySqlConnectionFactory.Open(); using var q=new MySqlCommand("SELECT id,nom,telephone,email,adresse,conditions_paiement FROM fournisseurs WHERE id=@id",c); q.Parameters.AddWithValue("@id",id); using var r=q.ExecuteReader(); return r.Read()?Map(r):null;}
 public void Add(Supplier x){using var c=MySqlConnectionFactory.Open(); using var q=new MySqlCommand("INSERT INTO fournisseurs(nom,telephone,email,adresse,conditions_paiement) VALUES(@n,@t,@e,@a,@p); SELECT LAST_INSERT_ID();",c); Bind(q,x); x.Id=Convert.ToInt32(q.ExecuteScalar());}
 public void Update(Supplier x){using var c=MySqlConnectionFactory.Open(); using var q=new MySqlCommand("UPDATE fournisseurs SET nom=@n,telephone=@t,email=@e,adresse=@a,conditions_paiement=@p WHERE id=@id",c); Bind(q,x); q.Parameters.AddWithValue("@id",x.Id); if(q.ExecuteNonQuery()==0) throw new InvalidOperationException("Fournisseur introuvable.");}
 private static void Bind(MySqlCommand q,Supplier x){q.Parameters.AddWithValue("@n",x.Name);q.Parameters.AddWithValue("@t",(object?)x.Phone??DBNull.Value);q.Parameters.AddWithValue("@e",(object?)x.Email??DBNull.Value);q.Parameters.AddWithValue("@a",(object?)x.Address??DBNull.Value);q.Parameters.AddWithValue("@p",(object?)x.PaymentTerms??DBNull.Value);}
 private static Supplier Map(MySqlDataReader r)=>new(){Id=r.GetInt32("id"),Name=r.GetString("nom"),Phone=r.IsDBNull(r.GetOrdinal("telephone"))?"":r.GetString("telephone"),Email=r.IsDBNull(r.GetOrdinal("email"))?"":r.GetString("email"),Address=r.IsDBNull(r.GetOrdinal("adresse"))?"":r.GetString("adresse"),PaymentTerms=r.IsDBNull(r.GetOrdinal("conditions_paiement"))?"":r.GetString("conditions_paiement")};
}
