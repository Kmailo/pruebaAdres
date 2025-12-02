using System.ComponentModel.DataAnnotations;
using MediatR;

namespace GestorAdquisiciones.Application.Gestor.Commands;

public record CrearAdquisicionCommand : IRequest<string>
{
    [Range(1, double.MaxValue, ErrorMessage = "El presupuesto debe ser mayor a 0")]
    public decimal Presupuesto { get; init; }
    public string UnidadAdministrativa { get; init; }
    public string Id { get; init; }
    public string TipoBienServicio { get; init; }
    public int Cantidad { get; init; }
    public decimal ValorUnitario { get; init; }
    public DateTime FechaAdquisicion { get; init; }
    public string Proveedor { get; init; }
    public string Documentacion { get; init; }
    public ICollection<HistorialAdquisicionDto> Historial { get; set; } 
}
public record HistorialAdquisicionDto
{
    public DateTime FechaCambio { get; init; }
    public string Accion { get; init; }
    public string Detalle { get; init; }
}