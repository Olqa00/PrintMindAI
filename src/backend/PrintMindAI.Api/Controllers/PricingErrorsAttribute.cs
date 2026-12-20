using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PrintMindAI.Api.Controllers;

public sealed class PricingErrorsAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        context.Result = context.Exception switch
        {
            ArgumentException or OverflowException => new BadRequestObjectResult(new ProblemDetails
            {
                Status = 400,
                Title = "Check values, job quantities, currency and margin."
            }),
            KeyNotFoundException => new NotFoundResult(),
            _ => null
        };
        context.ExceptionHandled = context.Result != null;
    }
}
