using System.Text.Json;

namespace GestorAdquisiciones.Domain.Exceptions;

public class AgavalException : System.Exception
{
    public AgavalException() { }

    public AgavalException(string message)
        : base(message) { }

    public AgavalException(string message, System.Exception innerException)
        : base(message, innerException) { }

    public string ToJson() => JsonSerializer.Serialize(this);
}

