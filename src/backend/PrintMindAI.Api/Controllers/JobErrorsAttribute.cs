using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PrintMindAI.Api.Controllers;

public sealed class JobErrorsAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        context.Result = context.Exception switch
        {
            ArgumentException => Error(400, "Check job or adjustment values."),
            KeyNotFoundException => new NotFoundResult(),
            InvalidOperationException => Error(409, "Check job status, available stock and previous submissions."),
            _ => null
        };
        context.ExceptionHandled = context.Result != null;
    }

    private static ObjectResult Error(int status, string title) =>
        new(new ProblemDetails { Status = status, Title = title }) { StatusCode = status };
}
