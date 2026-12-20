using System.Diagnostics;
using System.Net;
using PrintMindAI.Api.Diagnostics;
using PrintMindAI.Application;
using PrintMindAI.Infrastructure;
using PrintMindAI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddDashboardLogging(builder.Configuration);
builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 5080));
builder.Services.AddApplication();
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("PrintMind"));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            Activity.Current?.TraceId.ToString() ?? context.HttpContext.TraceIdentifier;
    };
});

var app = builder.Build();
app.UseMiddleware<RequestLogMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.MapHealthChecks("/health");
app.MapGet("/health/ready", async (PrintMindDbContext db, CancellationToken token) =>
    await db.Database.CanConnectAsync(token)
        ? Results.Ok()
        : Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "Database unavailable"));
app.Run();

public partial class Program
{
}
