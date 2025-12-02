using GestorAdquisiciones.Domain.Entities;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Queries;

public record ObtenerAdquisicionesQuery : IRequest<IEnumerable<Adquisicion>>
{
    public string? Proveedor { get; init; }
    public string? TipoBienServicio { get; init; }
    public DateTime? FechaDesde { get; init; }
}