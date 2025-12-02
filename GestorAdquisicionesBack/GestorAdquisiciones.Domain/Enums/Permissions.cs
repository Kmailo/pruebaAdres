
using GestorAdquisiciones.Domain.Attributes;

namespace GestorAdquisiciones.Domain.Enums;

public enum Permissions
{
    [StringValue("Visualizar")]
    READONLY,
    [StringValue("Modificar")]
    TRANSACTION
}