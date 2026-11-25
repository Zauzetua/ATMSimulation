using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ATMSimulation.Infraestructure.Persistence;

/// <summary>
/// Fábrica en tiempo de diseño para generación de migraciones EF Core sin depender del proyecto Web.
/// </summary>
public sealed class AtmDbContextFactory : IDesignTimeDbContextFactory<AtmDbContext>
{
    public AtmDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AtmDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("DefaultConnection")
            ?? "Server=localhost,1433;Database=ATMSimulation;User Id=sa;Password=Password123!;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(connectionString);
        return new AtmDbContext(optionsBuilder.Options);
    }
}
