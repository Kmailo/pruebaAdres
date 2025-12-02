using GestorAdquisiciones.Domain.Entities;

namespace GestorAdquisiciones.Domain.Ports;

public interface IHistorialAdquisicionRepository
{
    Task GuardarAsync(HistorialAdquisicion historialAdquisicion, CancellationToken cancellationToken);
    Task<IEnumerable<HistorialAdquisicion>> BuscarAsync(string id, CancellationToken cancellationToken);
}