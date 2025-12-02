using GestorAdquisiciones.Domain.Entities;
using GestorAdquisiciones.Domain.Ports;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Queries;

public class ObtenerAdquisicionesQueryHandler(IAdquisicionRepository adquisicionRepository) : IRequestHandler<ObtenerAdquisicionesQuery, IEnumerable<Adquisicion>>
{
    public async Task<IEnumerable<Adquisicion>> Handle(ObtenerAdquisicionesQuery request, CancellationToken cancellationToken)
        => await adquisicionRepository.ObtenerAdquisicionesFiltradasAsync(request.Proveedor,request.TipoBienServicio,request.FechaDesde,cancellationToken);
}