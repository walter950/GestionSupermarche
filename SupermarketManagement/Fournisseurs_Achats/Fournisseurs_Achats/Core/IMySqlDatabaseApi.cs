namespace Module04_Fournisseurs_Achats_API_NET10.Core;

public interface IMySqlDatabaseApi
{
    void Initialize();
    string? LoadSnapshot(string key);
    void SaveSnapshot(string key, string json);
    bool TestConnection(out string message);
}
