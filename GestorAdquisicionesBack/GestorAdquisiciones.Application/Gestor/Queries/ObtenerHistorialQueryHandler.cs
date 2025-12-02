using GestorAdquisiciones.Domain.Entities;
using GestorAdquisiciones.Domain.Ports;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Queries;

public class ObtenerHistorialQueryHandler(IHistorialAdquisicionRepository historialAdquisicionRepository) : IRequestHandler<ObtenerHistorialQuery, IEnumerable<HistorialAdquisicion>>
{
    public async Task<IEnumerable<HistorialAdquisicion>> Handle(ObtenerHistorialQuery request, CancellationToken cancellationToken)
        => await historialAdquisicionRepository.BuscarAsync(request.Id, cancellationToken);
}