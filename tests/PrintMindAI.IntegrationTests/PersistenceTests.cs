using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
public sealed class PersistenceTests
{
    [TestMethod]
    public async Task OwnerIsStableAcrossScopesAndIgnoresClientInput()
    {
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.AddHttpContextAccessor();
            }));
        using var scope = factory.Services.CreateScope();
        var accessor = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>();
        accessor.HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        accessor.HttpContext.Request.Headers["X-Owner-Id"] = Guid.Empty.ToString();
        accessor.HttpContext.Request.QueryString = new("?ownerId=" + Guid.Empty);
        var owner = scope.ServiceProvider.GetRequiredService<ICurrentUser>().UserId;
        Assert.AreEqual(new Guid("7fd1023b-c78c-4c93-93ea-3a94bc23d68e"), owner);
        accessor.HttpContext = null;
        using var next = factory.Services.CreateScope();
        Assert.AreEqual(owner, next.ServiceProvider.GetRequiredService<ICurrentUser>().UserId);
    }

    [TestMethod]
    public async Task DatabaseOutageOnlyFailsReadiness()
    {
        await using var factory = CreateFactory("Host=127.0.0.1;Port=1;Database=offline;Timeout=1");
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/health/ready");
        Assert.AreEqual(System.Net.HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.AreEqual("Healthy", await client.GetStringAsync("/health"));
    }

    [TestMethod]
    [TestCategory("Docker")]
    public async Task FreshPostgresMigratesTwiceAndReportsReady()
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        var token = deadline.Token;
        await using var postgres = new PostgreSqlBuilder("postgres:18.7").Build();
        await postgres.StartAsync(token);
        await using var factory = CreateFactory(postgres.GetConnectionString());
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        Assert.AreEqual(postgres.GetMappedPublicPort(5432),
            (ushort)new Npgsql.NpgsqlConnectionStringBuilder(db.Database.GetConnectionString()).Port);
        Assert.IsTrue(await db.Database.CanConnectAsync(token));
        Assert.IsEmpty((await db.Database.GetAppliedMigrationsAsync(token)).ToArray());
        await db.Database.MigrateAsync(token);
        await db.Database.MigrateAsync(token);
        var applied = await db.Database.GetAppliedMigrationsAsync(token);
        Assert.IsTrue(applied.Any(id => id.EndsWith("_Baseline", StringComparison.Ordinal)));
        Assert.IsEmpty((await db.Database.GetPendingMigrationsAsync(token)).ToArray());
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/health/ready", token);
        response.EnsureSuccessStatusCode();
    }

    private static WebApplicationFactory<Program> CreateFactory(string connection) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:PrintMind", connection));
}
