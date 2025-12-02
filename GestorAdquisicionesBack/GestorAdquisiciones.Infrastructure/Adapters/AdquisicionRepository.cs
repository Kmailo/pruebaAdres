using GestorAdquisiciones.Domain.Entities;
using GestorAdquisiciones.Domain.Ports;
using GestorAdquisiciones.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace GestorAdquisiciones.Infrastructure.Adapters;

public class AdquisicionRepository(PersistenceContext context) : IAdquisicionRepository
{
    public async Task GuardarAsync(Adquisicion adquisicion, CancellationToken cancellationToken)
    {
        context.Adquisiciones.Add(adquisicion);
        await context.SaveChangesAsync(cancellationToken);
    }
    public async Task ActualizarAsync(Adquisicion adquisicion, CancellationToken cancellationToken)
    {
        context.Adquisiciones.Update(adquisicion);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Adquisicion>> ObtenerAdquisicionesFiltradasAsync(string? proveedor, string? tipoBien, DateTime? fechaDesde, CancellationToken cancellationToken)
    {
        var query = context.Adquisiciones.AsNoTracking().Include(a => a.Historial).AsQueryable();

        if (!string.IsNullOrEmpty(proveedor))
            query = query.Where(x => x.Proveedor.Contains(proveedor));

        if (!string.IsNullOrEmpty(tipoBien))
            query = query.Where(x => x.TipoBienServicio.Contains(tipoBien));

        if (fechaDesde.HasValue)
            query = query.Where(x => x.FechaAdquisicion >= fechaDesde.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Adquisicion> BuscarAsync(string id, CancellationToken cancellationToken)
    {
        var query = context.Adquisiciones.AsNoTracking().Include(a => a.Historial).Where(x => x.Id == id).AsQueryable();
        return await query.FirstAsync(cancellationToken);
    }
}