using GestorAdquisiciones.Domain.Entities;
using GestorAdquisiciones.Domain.Ports;
using GestorAdquisiciones.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GestorAdquisiciones.Infrastructure.Adapters;

public class HistorialAdquisicionRepository(PersistenceContext context) : IHistorialAdquisicionRepository
{
    public async Task GuardarAsync(HistorialAdquisicion historialAdquisicion, CancellationToken cancellationToken)
    {
        context.HistorialAdquisiciones.Add(historialAdquisicion);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<HistorialAdquisicion>> BuscarAsync(string id, CancellationToken cancellationToken)
        => await context.HistorialAdquisiciones
                .AsNoTracking()
                .Where(h => h.AdquisicionId == id)
                .OrderByDescending(h => h.FechaCambio)
                .ToListAsync(cancellationToken);
}
    