
using GestorAdquisiciones.Domain.Attributes;

namespace GestorAdquisiciones.Domain.Enums;

public enum FileNames
{
    [StringValue("RangoCalculoCupoAliados")]
    ALIADOS,
    [StringValue("RangoCalculoCupoTiendaFisica")]
    TIENDA_FISICA,
    [StringValue("RangoCalculoCupoTiendaVirtual")]
    TIENDA_VIRTUAL
}