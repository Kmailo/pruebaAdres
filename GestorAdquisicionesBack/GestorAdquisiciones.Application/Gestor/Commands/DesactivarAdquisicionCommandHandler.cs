using GestorAdquisiciones.Domain.Entities;
using GestorAdquisiciones.Domain.Ports;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Commands;

public class DesactivarAdquisicionCommandHandler(
                                        IAdquisicionRepository adquisicionRepository
                                    ) : IRequestHandler<DesactivarAdquisicionCommand, bool>
{

    public async Task<bool> Handle(DesactivarAdquisicionCommand request, CancellationToken cancellationToken)
    {
        var entidad = await adquisicionRepository.BuscarAsync(request.Id, cancellationToken);

        if (entidad == null) return false;

        entidad.Activo = !entidad.Activo;
        
        var historial = new HistorialAdquisicion
        {
            AdquisicionId = entidad.Id,
            Accion = entidad.Activo ? "Reactivación" : "Desactivación",
            Detalle = entidad.Activo ? "Elemento reactivado" : "Baja lógica del sistema",
            FechaCambio = DateTime.UtcNow,
            Usuario = "Adres" 
        };
        entidad.Historial.Add(historial);
        await adquisicionRepository.ActualizarAsync(entidad,cancellationToken);

        return true;
    }
}