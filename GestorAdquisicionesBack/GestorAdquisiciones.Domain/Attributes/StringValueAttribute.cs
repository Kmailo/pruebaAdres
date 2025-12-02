namespace GestorAdquisiciones.Domain.Attributes;

[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field)]
public class StringValueAttribute : Attribute
{
    public string Value { get; private set; }

    public StringValueAttribute(string value)
    {
        Value = value;
    }
}

