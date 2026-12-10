using MySqlConnector;
namespace SupermarketManagement.Core;
public static class MySqlConnectionFactory { public static MySqlConnection Open(){var c=new MySqlConnection(DatabaseSettings.ConnectionString);c.Open();return c;} }
