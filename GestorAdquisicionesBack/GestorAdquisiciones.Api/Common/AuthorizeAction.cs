using GestorAdquisiciones.Domain.Enums;
using GestorAdquisiciones.Domain.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GestorAdquisiciones.Api.Common;

public class AuthorizeAction : IAuthorizationFilter
{
    private readonly string _permissionName;
    private const string HEADER = "Authorization";
    private const string BEARER = "Bearer ";
    private const string APP_NAME = "DataImporter";

    public AuthorizeAction(string permissionName)
    {
        _permissionName = permissionName;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.Request.Headers.TryGetValue(HEADER, out var jwt))
        {
            if (!TokenContainPermissions(jwt, _permissionName))
            {
                context.Result = new UnauthorizedResult();
            }
        }
        else
        {
            context.Result = new UnauthorizedResult();
        }
    }

    public static bool TokenContainPermissions(string? jwt, string permission)
    {
        if (jwt is not null)
        {
            var stream = jwt.Replace(BEARER, string.Empty);
            var permissions = Array.Empty<Claim>();
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(stream);

            if (jsonToken is JwtSecurityToken tokenS && jsonToken.ValidTo >= DateTime.UtcNow)
            {
                permissions = tokenS.Claims.Where(claim => claim.Value.Contains(APP_NAME)).ToArray();
            }

            if (permissions.Length > 0)
            {
                var permissionName = GetPermissionValue(permission);
                var permiso = Array.Find(permissions, permission => permission.Value.Equals(permissionName));

                if (permiso != null)
                {
                    return permiso.Value == permissionName;
                }
            }
        }

        return false;
    }

    private static string GetPermissionValue(string value)
    {
        var perssionEnum = (Permissions)Enum.Parse(typeof(Permissions), value, ignoreCase: true);
        return $"{APP_NAME}.{perssionEnum.GetValueFromAttribute()}";
    }
}

