using ATMSimulation.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ATMSimulation.IntegrationTests;

public sealed class SqlServerFixture : IAsyncLifetime
{
    public string ConnectionString { get; } =
        Environment.GetEnvironmentVariable("ATM_TEST_CONNECTION_STRING")
        ?? "Server=localhost,1433;Database=ATMSimulation_Tests;User Id=sa;Password=Password123!;TrustServerCertificate=True;";

    public AtmDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<AtmDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new AtmDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await using var context = CrearContexto();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var context = CrearContexto();
        await context.Database.EnsureDeletedAsync();
    }
}
