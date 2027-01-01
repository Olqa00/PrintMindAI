using System.Diagnostics;
using System.Net;
using PrintMindAI.Api.Diagnostics;
using PrintMindAI.Application;
using PrintMindAI.Application.Media;
using PrintMindAI.Infrastructure;
using PrintMindAI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
var ai = builder.Configuration.GetSection("AI");
if (ai["Mode"] is not (null or "Simulation") || ai.GetValue<bool>("AllowExternalCalls")
    || ai.GetValue<decimal>("MonthlyBudgetUsd") != 0m)
{
    throw new InvalidOperationException("Only local AI simulation with a zero budget is supported.");
}

builder.Logging.AddDashboardLogging(builder.Configuration);
builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 5080));
builder.Services.AddOptions<ResourceOptions>()
    .BindConfiguration("Resources")
    .Validate(o => o.MaxConcurrentWrites is >= 1 and <= 16 && o.MaxJsonBytes is >= 65536 and <= 4194304,
        "Invalid resource limits.")
    .ValidateOnStart();
builder.Services.AddApplication();
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks();
var media = builder.Configuration.GetSection("Media");
var limits = new ImageLimits(media.GetValue("MaxBytes", 25 * 1024 * 1024),
    media.GetValue("MaxPixels", 50000000), media.GetValue("MaxFiles", 10));
if (limits.MaxBytes is <= 0 or > 26214400 || limits.MaxPixels is <= 0 or > 50000000 || limits.MaxFiles is <= 0 or > 10)
{
    throw new InvalidOperationException("Invalid media limits.");
}

builder.Services.AddImageStorage(media["Root"] ?? (OperatingSystem.IsWindows()
    ? @"C:\PrintMindAIData\Storage"
    : "/media-store"), limits);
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
app.UseMiddleware<LocalRequestMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapSimulations();
    app.MapEvaluations();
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
