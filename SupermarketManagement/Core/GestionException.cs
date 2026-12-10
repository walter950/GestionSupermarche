namespace SupermarketManagement.Core;

/// <summary>
/// Exception personnalisée utilisée pour signaler une règle métier non respectée.
/// </summary>
public class GestionException : Exception
{
    public GestionException(string message) : base(message) { }
    public GestionException(string message, Exception innerException)
        : base(message, innerException) { }
}
