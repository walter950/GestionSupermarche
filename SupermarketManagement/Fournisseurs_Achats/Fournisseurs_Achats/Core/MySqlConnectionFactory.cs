using MySqlConnector;
namespace Module04_Fournisseurs_Achats_API_NET10.Core;
public static class MySqlConnectionFactory
{ public static MySqlConnection Open() { var c=new MySqlConnection(DatabaseSettings.ConnectionString); c.Open(); return c; } }
