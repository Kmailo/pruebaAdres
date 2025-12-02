using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GestorAdquisiciones.Domain.Entities;

public class HistorialAdquisicion
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Adquisicion")]
    public string AdquisicionId { get; set; } = string.Empty;

    [JsonIgnore]
    public Adquisicion? Adquisicion { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; } = DateTime.UtcNow;
    public string Usuario { get; set; } = "Sistema";
}