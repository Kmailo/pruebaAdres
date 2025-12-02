using System.Text.Json;

namespace GestorAdquisiciones.Domain.Exception;

public class AppException : System.Exception
{
    public AppException() { }

    public AppException(string message)
        : base(message) { }

    public AppException(string message, System.Exception innerException)
        : base(message, innerException) { }

    public string ToJson() => JsonSerializer.Serialize(this);
}

