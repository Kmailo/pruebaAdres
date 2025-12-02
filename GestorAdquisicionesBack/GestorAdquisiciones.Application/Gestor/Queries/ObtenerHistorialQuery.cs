using GestorAdquisiciones.Domain.Entities;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Queries;
public record ObtenerHistorialQuery(string Id) : IRequest<IEnumerable<HistorialAdquisicion>>;