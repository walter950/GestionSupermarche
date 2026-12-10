
using MySqlConnector;
using SupermarketManagement.Core;
using SupermarketManagement.Products.Models;
using SupermarketManagement.Products.Repositories.Interfaces;

namespace SupermarketManagement.Products.Repositories.Implementations;

public class ProductRepository : IProductRepository
{
    public ProductRepository()
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            "SELECT COUNT(*) FROM categories",
            connection);

        if (Convert.ToInt32(command.ExecuteScalar()) == 0)
        {
            using var insert = new MySqlCommand(
                "INSERT INTO categories(nom) VALUES ('Alimentation'), ('Boissons')",
                connection);

            insert.ExecuteNonQuery();
        }
    }

    // Liste des produits
    public IReadOnlyList<Product> GetAll()
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            @"SELECT p.id, p.designation, p.code_barres,
                     p.categorie_id, c.nom,
                     p.prix_achat, p.prix_vente,
                     p.stock_actuel, p.seuil_alerte, p.actif
              FROM produits p
              JOIN categories c ON c.id = p.categorie_id
              ORDER BY p.id",
            connection);

        using var reader = command.ExecuteReader();

        var products = new List<Product>();

        while (reader.Read())
            products.Add(MapProduct(reader));

        return products;
    }

    // Recherche d'un produit par identifiant
    public Product? GetById(int id)
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            @"SELECT p.id, p.designation, p.code_barres,
                     p.categorie_id, c.nom,
                     p.prix_achat, p.prix_vente,
                     p.stock_actuel, p.seuil_alerte, p.actif
              FROM produits p
              JOIN categories c ON c.id = p.categorie_id
              WHERE p.id = @id",
            connection);

        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();

        return reader.Read() ? MapProduct(reader) : null;
    }

    // Liste des catégories
    public IReadOnlyList<Category> GetCategories()
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            "SELECT id, nom FROM categories ORDER BY nom",
            connection);

        using var reader = command.ExecuteReader();

        var categories = new List<Category>();

        while (reader.Read())
        {
            categories.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return categories;
    }

    // Ajouter une catégorie
    public Category AddCategory(Category category)
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            @"INSERT INTO categories(nom)
              VALUES (@name);
              SELECT LAST_INSERT_ID();",
            connection);

        command.Parameters.AddWithValue("@name", category.Name);

        category.Id = Convert.ToInt32(command.ExecuteScalar());

        return category;
    }

    // Ajouter un produit
    public Product Add(Product product)
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            @"INSERT INTO produits
              (reference, designation, categorie_id,
               prix_achat, prix_vente, stock_actuel,
               seuil_alerte, actif, code_barres, tva)
              VALUES
              (@reference, @name, @category,
               @purchase, @selling, @quantity,
               @minimum, 1, @barcode, 0);
              SELECT LAST_INSERT_ID();",
            connection);

        command.Parameters.AddWithValue(
            "@reference",
            "PRD-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant());

        BindProduct(command, product);

        command.Parameters.AddWithValue("@quantity", product.Quantity);

        product.Id = Convert.ToInt32(command.ExecuteScalar());

        return product;
    }

    // Modifier un produit
    public void Update(Product product)
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            @"UPDATE produits
              SET designation = @name,
                  code_barres = @barcode,
                  categorie_id = @category,
                  prix_achat = @purchase,
                  prix_vente = @selling,
                  seuil_alerte = @minimum,
                  actif = @active
              WHERE id = @id",
            connection);

        BindProduct(command, product);

        command.Parameters.AddWithValue("@active", product.IsActive);
        command.Parameters.AddWithValue("@id", product.Id);

        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Produit introuvable.");
    }

    // Désactiver un produit
    public void Deactivate(int id)
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            "UPDATE produits SET actif = 0 WHERE id = @id",
            connection);

        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }

    // Enregistrer un mouvement de stock
    public void AddMovement(StockMovement movement)
    {
        if (movement.Quantity <= 0)
            throw new ArgumentException("La quantité doit être supérieure à zéro.");

        int stockChange = movement.Type switch
        {
            StockMovementType.Entry => movement.Quantity,
            StockMovementType.Exit => -movement.Quantity,
            StockMovementType.Loss => -movement.Quantity,
            _ => throw new ArgumentOutOfRangeException(
                nameof(movement.Type),
                "Type de mouvement inconnu.")
        };

        string databaseType = movement.Type switch
        {
            StockMovementType.Entry => "ENTREE",
            StockMovementType.Exit => "SORTIE",
            StockMovementType.Loss => "PERTE",
            _ => throw new ArgumentOutOfRangeException(nameof(movement.Type))
        };

        using var connection = MySqlConnectionFactory.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var updateStock = new MySqlCommand(
                @"UPDATE produits
                  SET stock_actuel = stock_actuel + @change
                  WHERE id = @id
                    AND stock_actuel + @change >= 0",
                connection,
                transaction);

            updateStock.Parameters.AddWithValue("@change", stockChange);
            updateStock.Parameters.AddWithValue("@id", movement.ProductId);

            if (updateStock.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    "Produit introuvable ou stock insuffisant.");
            }

            using var insertMovement = new MySqlCommand(
                @"INSERT INTO mouvements_stock
                  (produit_id, type, quantite, motif, date_mouvement)
                  VALUES
                  (@id, @type, @quantity, @reason, @date)",
                connection,
                transaction);

            insertMovement.Parameters.AddWithValue("@id", movement.ProductId);
            insertMovement.Parameters.AddWithValue("@type", databaseType);
            insertMovement.Parameters.AddWithValue("@quantity", movement.Quantity);
            insertMovement.Parameters.AddWithValue("@reason", movement.Reason ?? "");
            insertMovement.Parameters.AddWithValue("@date", movement.Date);

            insertMovement.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // Historique des mouvements
    public IReadOnlyList<StockMovement> GetMovements()
    {
        using var connection = MySqlConnectionFactory.Open();

        using var command = new MySqlCommand(
            @"SELECT id, produit_id, type,
                     quantite, date_mouvement, motif
              FROM mouvements_stock
              ORDER BY id DESC",
            connection);

        using var reader = command.ExecuteReader();

        var movements = new List<StockMovement>();

        while (reader.Read())
        {
            movements.Add(new StockMovement
            {
                Id = reader.GetInt32(0),
                ProductId = reader.GetInt32(1),
                Type = ParseMovementType(reader.GetString(2)),
                Quantity = reader.GetInt32(3),
                Date = reader.GetDateTime(4),
                Reason = reader.IsDBNull(5) ? "" : reader.GetString(5)
            });
        }

        return movements;
    }

    // Paramètres communs des produits
    private static void BindProduct(MySqlCommand command, Product product)
    {
        command.Parameters.AddWithValue("@name", product.Name);

        command.Parameters.AddWithValue(
            "@barcode",
            (object?)product.Barcode ?? DBNull.Value);

        command.Parameters.AddWithValue("@category", product.CategoryId);
        command.Parameters.AddWithValue("@purchase", product.PurchasePrice);
        command.Parameters.AddWithValue("@selling", product.SellingPrice);
        command.Parameters.AddWithValue("@minimum", product.MinimumStock);
    }

    // Conversion du résultat SQL en objet Product
    private static Product MapProduct(MySqlDataReader reader)
    {
        return new Product
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Barcode = reader.IsDBNull(2) ? null : reader.GetString(2),
            CategoryId = reader.GetInt32(3),
            CategoryName = reader.GetString(4),
            PurchasePrice = reader.GetDecimal(5),
            SellingPrice = reader.GetDecimal(6),
            Quantity = reader.GetInt32(7),
            MinimumStock = reader.GetInt32(8),
            IsActive = reader.GetBoolean(9)
        };
    }

    // Conversion du type de mouvement MySQL en enum C#
    private static StockMovementType ParseMovementType(string type)
    {
        return type.Trim().ToUpperInvariant() switch
        {
            "ENTREE" or "ENTRÉE" => StockMovementType.Entry,
            "SORTIE" => StockMovementType.Exit,
            "PERTE" => StockMovementType.Loss,
            _ => throw new InvalidOperationException(
                $"Type de mouvement MySQL inconnu : {type}")
        };
    }
}

