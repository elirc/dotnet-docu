using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetDocu.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace NetDocu.Api.IntegrationTests;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private PostgreSqlContainer? _postgres;
    private string? _connectionString;

    public bool TestcontainersEnabled =>
        string.Equals(Environment.GetEnvironmentVariable("RUN_TESTCONTAINERS"), "true", StringComparison.OrdinalIgnoreCase);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        if (!string.IsNullOrWhiteSpace(_connectionString))
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString);
        }
    }

    public async Task InitializeAsync()
    {
        if (!TestcontainersEnabled)
        {
            return;
        }

        _postgres = new PostgreSqlBuilder()
            .WithImage("postgres:16-alpine")
            .WithDatabase("netdocu_tests")
            .WithUsername("netdocu")
            .WithPassword("netdocu_dev_password")
            .Build();

        await _postgres.StartAsync();
        _connectionString = _postgres.GetConnectionString();

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        if (_postgres is not null)
        {
            await _postgres.DisposeAsync();
        }

        await base.DisposeAsync();
    }
}
