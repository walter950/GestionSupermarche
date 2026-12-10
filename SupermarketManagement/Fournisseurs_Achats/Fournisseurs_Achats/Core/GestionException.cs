namespace Module04_Fournisseurs_Achats_API_NET10.Core;

/// <summary>Exception métier utilisée pour afficher des erreurs compréhensibles à l'utilisateur.</summary>
public sealed class GestionException : Exception
{
    public GestionException(string message) : base(message) { }
}
