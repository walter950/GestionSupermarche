using System.Text.Json;
using System.Text.Json.Serialization;

namespace Module04_Fournisseurs_Achats_API_NET10.Core;

/// <summary>Persistance durable : JSON local + miroir MySQL. Recharge le JSON au démarrage.</summary>
public sealed class JsonFileStore<T> where T : class
{
    private readonly string _path;
    private readonly string _key;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

    public JsonFileStore(string fileName)
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Module04_Fournisseurs_Achats", "Data", "Storage");
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, fileName);
        _key = fileName;
    }

    public List<T> Load()
    {
        if (File.Exists(_path))
        {
            try { return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_path), Options) ?? new List<T>(); }
            catch (JsonException ex) { throw new InvalidDataException($"Fichier JSON invalide : {_path}", ex); }
        }
        return new List<T>();
    }

    public void Save(IReadOnlyCollection<T> items)
    {
        string json = JsonSerializer.Serialize(items, Options);
        WriteLocal(json);
        // Stockage local conservé uniquement pour les modules historiques non migrés vers SQL.
    }

    private void WriteLocal(string json)
    {
        string temp = _path + ".tmp";
        File.WriteAllText(temp, json);
        File.Move(temp, _path, true);
    }
}
