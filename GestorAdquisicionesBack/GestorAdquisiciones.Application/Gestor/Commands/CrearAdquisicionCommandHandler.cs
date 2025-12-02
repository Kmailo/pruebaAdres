using System.Text.Json;
using GestorAdquisiciones.Domain.Entities;
using GestorAdquisiciones.Domain.Ports;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Commands;

public class CrearAdquisicionCommandHandler(
                                        IAdquisicionRepository adquisicionRepository,
                                        IHistorialAdquisicionRepository historialAdquisicionRepository
                                    ) : IRequestHandler<CrearAdquisicionCommand, string>
{

    public async Task<string> Handle(CrearAdquisicionCommand request, CancellationToken cancellationToken)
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

        await adquisicionRepository.GuardarAsync(entidad,cancellationToken);

        return entidad.Id;
    }
}