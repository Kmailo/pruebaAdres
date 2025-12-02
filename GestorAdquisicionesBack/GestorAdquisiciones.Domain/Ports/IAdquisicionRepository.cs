using GestorAdquisiciones.Domain.Entities;

namespace GestorAdquisiciones.Domain.Ports;

public interface IAdquisicionRepository
{
    Task GuardarAsync(Adquisicion adquisicion, CancellationToken cancellationToken);
    Task<IEnumerable<Adquisicion>> ObtenerAdquisicionesFiltradasAsync(string? proveedor, string? tipoBien, DateTime? fechaDesde, CancellationToken cancellationToken);
    Task<Adquisicion> BuscarAsync(string id, CancellationToken cancellationToken);
    Task ActualizarAsync(Adquisicion adquisicion, CancellationToken cancellationToken);
}