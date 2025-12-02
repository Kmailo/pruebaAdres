using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestorAdquisiciones.Domain.Entities;

public class Adquisicion
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; } = string.Empty;
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Presupuesto { get; set; }
    public string UnidadAdministrativa { get; set; } = string.Empty;
    public string TipoBienServicio { get; set; } = string.Empty;
    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorUnitario { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ValorTotal { get; set; }

    public DateTime FechaAdquisicion { get; set; }
    public string Proveedor { get; set; } = string.Empty;
    public string Documentacion { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public ICollection<HistorialAdquisicion> Historial { get; set; } = new List<HistorialAdquisicion>();
}