using System.Net;
using GestorAdquisiciones.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestorAdquisiciones.Api.Filters;

public class AppExceptionFilterAttribute(ILogger<Exception> logger, IConfiguration configuration) : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
       
        var message = context.Exception.Message;
        
        logger.LogError(context.Exception, "{Message}-{Exception}",message,configuration.GetSection("NameExceptionSystem").GetValue<string>("Type"));
        if (!(context.Exception is AgavalException))
        {
            context.HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            logger.LogError(context.Exception,"{Message}-{Exception}",message,configuration.GetSection("NameExceptionSystem").GetValue<string>("Type"));
        }
        else
        {
            logger.LogError(context.Exception, "{Message}-{Exception}",message,configuration.GetSection("NameExceptionDomain").GetValue<string>("Type"));
        }

        var msg = new
        {
            message,
            ExceptionType = context.Exception.GetType().ToString()
        };

        context.Result = new ObjectResult(msg);
    }
}
