using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PrintMindAI.Api.Controllers;

public sealed class MediaGuardAttribute : ActionFilterAttribute, IExceptionFilter
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var request = context.HttpContext.Request;
        if (!HttpMethods.IsGet(request.Method) && request.Headers["X-PrintMind"] != "media")
        {
            context.Result = new BadRequestResult();
        }
    }

    public void OnException(ExceptionContext context)
    {
        var status = context.Exception switch
        {
            ArgumentException or InvalidDataException => 400,
            KeyNotFoundException or FileNotFoundException or DirectoryNotFoundException => 404,
            InvalidOperationException => 409,
            IOException or UnauthorizedAccessException => 503,
            _ => 0
        };
        if (status != 0)
        {
            context.Result = new StatusCodeResult(status);
            context.ExceptionHandled = true;
        }
    }
}
