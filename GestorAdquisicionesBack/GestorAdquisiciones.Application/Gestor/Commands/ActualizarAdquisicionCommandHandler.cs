using GestorAdquisiciones.Domain.Entities;
using GestorAdquisiciones.Domain.Ports;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Commands;

public class ActualizarAdquisicionCommandHandler(
                                        IAdquisicionRepository adquisicionRepository
                                    ) : IRequestHandler<ActualizarAdquisicionCommand, bool>
{

    public async Task<bool> Handle(ActualizarAdquisicionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entidad = new Adquisicion
            {
                Id = request.Id,
                Presupuesto = request.Presupuesto,
                UnidadAdministrativa = request.UnidadAdministrativa,
                TipoBienServicio = request.TipoBienServicio,
                Cantidad = request.Cantidad,
                ValorUnitario = request.ValorUnitario,
                ValorTotal = request.Cantidad * request.ValorUnitario, 
                FechaAdquisicion = request.FechaAdquisicion,
                Proveedor = request.Proveedor,
                Documentacion = request.Documentacion,
                Activo = true,
                Historial = request.Historial.Select(his => new HistorialAdquisicion
                {
                    AdquisicionId = request.Id,
                    Accion = his.Accion,
                    Detalle = his.Detalle,
                    FechaCambio = his.FechaCambio
                }).ToList()
            };

            await adquisicionRepository.ActualizarAsync(entidad,cancellationToken);

            return true;
        }
        catch (System.Exception)
        {
            return false;
        }
    }
}