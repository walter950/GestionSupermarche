namespace SupermarketManagement.Core;

/// <summary>Configuration locale demandée pour MySQL. À remplacer par des variables d'environnement en production.</summary>
public static class DatabaseSettings
{
    public const string ConnectionString = "Server=127.0.0.1;Port=3306;Database=gestion_supermarche;User ID=shop;Password=123456;SslMode=None;AllowPublicKeyRetrieval=True;CharSet=utf8mb4;";
}
