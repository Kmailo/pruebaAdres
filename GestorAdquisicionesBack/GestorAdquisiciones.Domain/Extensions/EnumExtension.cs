
using GestorAdquisiciones.Domain.Attributes;

namespace GestorAdquisiciones.Domain.Extensions;

public static class EnumExtension{
    public static string GetValueFromAttribute(this Enum enumValue){
        var type = enumValue.GetType();
        var fieldInfo = type.GetField(enumValue.ToString());
        var attributes = (StringValueAttribute[])fieldInfo!.GetCustomAttributes(typeof(StringValueAttribute),false);

        return attributes.Length > 0 ? attributes[0].Value : enumValue.ToString();
    }
}