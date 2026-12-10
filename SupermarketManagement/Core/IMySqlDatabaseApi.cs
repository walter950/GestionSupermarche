namespace SupermarketManagement.Core;

public interface IMySqlDatabaseApi
{
    void Initialize();
    string? LoadSnapshot(string key);
    void SaveSnapshot(string key, string json);
    bool TestConnection(out string message);
}
