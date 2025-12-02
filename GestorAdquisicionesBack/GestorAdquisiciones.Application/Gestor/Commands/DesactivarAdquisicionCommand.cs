using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Commands;
public record DesactivarAdquisicionCommand(string Id) : IRequest<bool>;