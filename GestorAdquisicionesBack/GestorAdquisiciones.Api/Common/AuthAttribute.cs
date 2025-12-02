using Microsoft.AspNetCore.Mvc;

namespace GestorAdquisiciones.Api.Common;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthAttribute : TypeFilterAttribute
{
    public AuthAttribute(string permissionName) : base(typeof(AuthorizeAction))
    {
        Arguments = new object[]
        {
                permissionName
        };
    }
}

