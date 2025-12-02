namespace GestorAdquisiciones.Domain.Enums;

[AttributeUsage(AttributeTargets.Field)]
public class CharValueAttribute : Attribute
{
    public char Value { get; private set; }

    public CharValueAttribute(char value)
    {
        Value = value;
    }
}
