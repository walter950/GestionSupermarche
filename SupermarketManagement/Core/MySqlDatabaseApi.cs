using MySqlConnector;
using System.Text.Json;

namespace SupermarketManagement.Core;

/// <summary>
/// API d'accès MySQL : contrôle la connexion, vérifie le schéma fourni et conserve un instantané
/// JSON de chaque repository dans la table technique application_snapshots.
/// Les fichiers JSON locaux restent également écrits pour assurer une sauvegarde indépendante.
/// </summary>
public sealed class MySqlDatabaseApi : IMySqlDatabaseApi
{
    private readonly string _connectionString;
    public MySqlDatabaseApi(string? connectionString = null) => _connectionString = connectionString ?? DatabaseSettings.ConnectionString;

    public void Initialize()
    { using var connection = new MySqlConnection(_connectionString); connection.Open(); VerifyBusinessSchema(connection); }

    private static void VerifyBusinessSchema(MySqlConnection connection)
    {
        string[] required = { "categories", "commandes_fournisseur", "fournisseurs", "journal_audit", "lignes_commande", "lignes_vente", "lots", "mouvements_stock", "paiements", "produits", "utilisateurs", "ventes" };
        const string sql = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = @name";
        var missing = new List<string>();
        foreach (string table in required)
        {
            using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@name", table);
            if (Convert.ToInt32(cmd.ExecuteScalar()) == 0) missing.Add(table);
        }
        if (missing.Count > 0)
            throw new InvalidOperationException("Schéma SQL incomplet. Tables absentes : " + string.Join(", ", missing) + ". Importez gestion_supermarche.sql dans la base gestion_supermarche.");
    }

    public string? LoadSnapshot(string key)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand("SELECT json_data FROM application_snapshots WHERE snapshot_key=@key", connection);
        command.Parameters.AddWithValue("@key", key);
        return command.ExecuteScalar() as string;
    }

    public void SaveSnapshot(string key, string json)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        const string sql = @"INSERT INTO application_snapshots(snapshot_key,json_data) VALUES(@key,@json)
            ON DUPLICATE KEY UPDATE json_data=VALUES(json_data), updated_at=CURRENT_TIMESTAMP";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@key", key);
        command.Parameters.AddWithValue("@json", json);
        command.ExecuteNonQuery();
        SyncBusinessTables(connection, key, json);
    }

    // Projection des repositories vers les tables relationnelles existantes du dump phpMyAdmin.
    // Les collections qui n'ont pas d'équivalent dans le dump (ex. clients/fidélité) restent dans les snapshots.
    private static void SyncBusinessTables(MySqlConnection connection, string key, string json)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array) return;
        foreach (JsonElement item in doc.RootElement.EnumerateArray())
        {
            switch (key)
            {
                case "categories.json":
                    Execute(connection, "INSERT INTO categories(id,nom) VALUES(@id,@name) ON DUPLICATE KEY UPDATE nom=VALUES(nom)",
                        ("@id", Int(item,"Id")), ("@name", Str(item,"Name")));
                    break;
                case "products-shared.json":
                    Execute(connection, @"INSERT INTO produits(id,reference,designation,categorie_id,prix_achat,prix_vente,stock_actuel,seuil_alerte,actif,code_barres,tva)
                        VALUES(@id,@ref,@name,@category,@buy,@sell,@qty,@min,@active,@barcode,0)
                        ON DUPLICATE KEY UPDATE designation=VALUES(designation),categorie_id=VALUES(categorie_id),prix_achat=VALUES(prix_achat),prix_vente=VALUES(prix_vente),stock_actuel=VALUES(stock_actuel),seuil_alerte=VALUES(seuil_alerte),actif=VALUES(actif),code_barres=VALUES(code_barres)",
                        ("@id",Int(item,"Id")),("@ref","PROD-"+Int(item,"Id").ToString("D6")),("@name",Str(item,"Name")),("@category",Int(item,"CategoryId")),("@buy",Dec(item,"PurchasePrice")),("@sell",Dec(item,"SellingPrice")),("@qty",Int(item,"Quantity")),("@min",Int(item,"MinimumStock")),("@active",Bool(item,"IsActive")?1:0),("@barcode",NullableStr(item,"Barcode")));
                    break;
                case "suppliers.json":
                    Execute(connection, @"INSERT INTO fournisseurs(id,nom,telephone,email,adresse,conditions_paiement) VALUES(@id,@name,@phone,@email,@address,@terms)
                        ON DUPLICATE KEY UPDATE nom=VALUES(nom),telephone=VALUES(telephone),email=VALUES(email),adresse=VALUES(adresse),conditions_paiement=VALUES(conditions_paiement)",
                        ("@id",Int(item,"Id")),("@name",Str(item,"Name")),("@phone",NullableStr(item,"Phone")),("@email",NullableStr(item,"Email")),("@address",NullableStr(item,"Address")),("@terms",NullableStr(item,"PaymentTerms")));
                    break;
                case "users.json":
                    string username = Str(item,"NomUtilisateur");
                    string email = username + "@local.supermarket";
                    string hash = Str(item,"SaltMotDePasse") + ":" + Str(item,"HashMotDePasse");
                    Execute(connection, @"INSERT INTO utilisateurs(id,nom,email,mot_de_passe_hash,role,actif,date_creation) VALUES(@id,@name,@email,@hash,@role,@active,@created)
                        ON DUPLICATE KEY UPDATE nom=VALUES(nom),email=VALUES(email),mot_de_passe_hash=VALUES(mot_de_passe_hash),role=VALUES(role),actif=VALUES(actif)",
                        ("@id",Int(item,"Id")),("@name",Str(item,"NomComplet")),("@email",email),("@hash",hash),("@role",Str(item,"Role")),("@active",Bool(item,"EstActif")?1:0),("@created",Date(item,"DateCreation")));
                    break;
                case "stock-movements-shared.json":
                    Execute(connection, @"INSERT INTO mouvements_stock(id,produit_id,type,quantite,date_mouvement,motif,utilisateur_id) VALUES(@id,@product,@type,@qty,@date,@reason,NULL)
                        ON DUPLICATE KEY UPDATE produit_id=VALUES(produit_id),type=VALUES(type),quantite=VALUES(quantite),date_mouvement=VALUES(date_mouvement),motif=VALUES(motif)",
                        ("@id",Int(item,"Id")),("@product",Int(item,"ProductId")),("@type",Str(item,"Type")),("@qty",Int(item,"Quantity")),("@date",Date(item,"Date")),("@reason",NullableStr(item,"Reason")));
                    break;
                case "sales.json":
                    int saleId = Int(item,"Id");
                    string saleNumber = "V-" + saleId.ToString("D8");
                    Execute(connection, @"INSERT INTO ventes(id,numero,date_vente,caissier_id,total_ht,tva,total_ttc,statut)
                        VALUES(@id,@number,@date,COALESCE((SELECT MIN(id) FROM utilisateurs),1),@ht,0,@ttc,@status)
                        ON DUPLICATE KEY UPDATE numero=VALUES(numero),date_vente=VALUES(date_vente),total_ht=VALUES(total_ht),total_ttc=VALUES(total_ttc),statut=VALUES(statut)",
                        ("@id",saleId),("@number",saleNumber),("@date",Date(item,"Date")),("@ht",Dec(item,"SubTotal")),("@ttc",Dec(item,"Total")),("@status",Bool(item,"IsCancelled")?"ANNULEE":"VALIDEE"));
                    if (Try(item,"Lines",out JsonElement saleLines) && saleLines.ValueKind==JsonValueKind.Array)
                    {
                        int lineIndex=0;
                        foreach (JsonElement line in saleLines.EnumerateArray())
                        {
                            lineIndex++;
                            Execute(connection, @"INSERT INTO lignes_vente(id,vente_id,produit_id,quantite,prix_unitaire,remise) VALUES(@id,@sale,@product,@qty,@price,0)
                                ON DUPLICATE KEY UPDATE vente_id=VALUES(vente_id),produit_id=VALUES(produit_id),quantite=VALUES(quantite),prix_unitaire=VALUES(prix_unitaire)",
                                ("@id",saleId*10000+lineIndex),("@sale",saleId),("@product",Int(line,"ProductId")),("@qty",Int(line,"Quantity")),("@price",Dec(line,"UnitPrice")));
                        }
                    }
                    if (Try(item,"Payments",out JsonElement payments) && payments.ValueKind==JsonValueKind.Array)
                    {
                        int paymentIndex=0;
                        foreach (JsonElement payment in payments.EnumerateArray())
                        {
                            paymentIndex++;
                            Execute(connection, @"INSERT INTO paiements(id,vente_id,mode,montant,reference) VALUES(@id,@sale,@mode,@amount,NULL)
                                ON DUPLICATE KEY UPDATE vente_id=VALUES(vente_id),mode=VALUES(mode),montant=VALUES(montant)",
                                ("@id",saleId*100+paymentIndex),("@sale",saleId),("@mode",Str(payment,"Method")),("@amount",Dec(payment,"Amount")));
                        }
                    }
                    break;
                case "purchase-orders.json":
                    int orderId = Int(item,"Id");
                    Execute(connection, @"INSERT INTO commandes_fournisseur(id,fournisseur_id,date_commande,statut,total_ht,total_ttc) VALUES(@id,@supplier,@date,@status,@ht,@ttc)
                        ON DUPLICATE KEY UPDATE fournisseur_id=VALUES(fournisseur_id),date_commande=VALUES(date_commande),statut=VALUES(statut),total_ht=VALUES(total_ht),total_ttc=VALUES(total_ttc)",
                        ("@id",orderId),("@supplier",Int(item,"SupplierId")),("@date",Date(item,"OrderDate")),("@status",Str(item,"Status")),("@ht",Dec(item,"TotalHT")),("@ttc",Dec(item,"TotalTTC")));
                    if (Try(item,"Lines",out JsonElement lines) && lines.ValueKind==JsonValueKind.Array)
                        foreach (JsonElement line in lines.EnumerateArray())
                            Execute(connection, @"INSERT INTO lignes_commande(id,commande_id,produit_id,quantite_commandee,quantite_recue,prix_unitaire) VALUES(@id,@order,@product,@ordered,@received,@price)
                                ON DUPLICATE KEY UPDATE commande_id=VALUES(commande_id),produit_id=VALUES(produit_id),quantite_commandee=VALUES(quantite_commandee),quantite_recue=VALUES(quantite_recue),prix_unitaire=VALUES(prix_unitaire)",
                                ("@id",Int(line,"Id")),("@order",orderId),("@product",ParseReference(Str(line,"ProductReference"))),("@ordered",Int(line,"OrderedQuantity")),("@received",Int(line,"ReceivedQuantity")),("@price",Dec(line,"UnitPrice")));
                    break;
            }
        }
    }

    private static void Execute(MySqlConnection c, string sql, params (string Name, object? Value)[] values)
    {
        using var cmd = new MySqlCommand(sql,c);
        foreach (var pair in values) cmd.Parameters.AddWithValue(pair.Name, pair.Value ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
    private static bool Try(JsonElement e,string name,out JsonElement value) => e.TryGetProperty(name,out value) || e.TryGetProperty(char.ToLowerInvariant(name[0])+name[1..],out value);
    private static string Str(JsonElement e,string n) => Try(e,n,out var v) && v.ValueKind==JsonValueKind.String ? v.GetString() ?? "" : (Try(e,n,out v) ? v.ToString() : "");
    private static string? NullableStr(JsonElement e,string n) => string.IsNullOrWhiteSpace(Str(e,n)) ? null : Str(e,n);
    private static int Int(JsonElement e,string n) => Try(e,n,out var v) && v.TryGetInt32(out int x) ? x : 0;
    private static decimal Dec(JsonElement e,string n) => Try(e,n,out var v) && v.TryGetDecimal(out decimal x) ? x : 0m;
    private static bool Bool(JsonElement e,string n) => Try(e,n,out var v) && (v.ValueKind==JsonValueKind.True || (v.ValueKind==JsonValueKind.Number && v.GetInt32()!=0));
    private static DateTime Date(JsonElement e,string n) => Try(e,n,out var v) && v.ValueKind==JsonValueKind.String && DateTime.TryParse(v.GetString(),out var d) ? d : DateTime.Now;
    private static int ParseReference(string reference) => int.TryParse(reference,out int id) ? id : throw new InvalidOperationException($"Référence produit non numérique pour la synchronisation SQL : {reference}");

    public bool TestConnection(out string message)
    {
        try { using var c = new MySqlConnection(_connectionString); c.Open(); message = $"Connexion MySQL réussie à la base : {c.Database}"; return true; }
        catch (Exception ex) { message = "Connexion MySQL impossible : " + ex.Message; return false; }
    }
}

/// <summary>Instance configurée au démarrage et utilisée par les JsonFileStore.</summary>
public static class DatabaseRuntime
{
    public static MySqlDatabaseApi? Current { get; private set; }
    public static void Configure(MySqlDatabaseApi api) => Current = api;
}
