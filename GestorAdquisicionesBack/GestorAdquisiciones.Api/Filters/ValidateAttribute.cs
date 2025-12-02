using Microsoft.AspNetCore.Mvc.Filters;

namespace GestorAdquisiciones.Api.Filters;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
public class ValidateAttribute : ExceptionFilterAttribute
{

}

