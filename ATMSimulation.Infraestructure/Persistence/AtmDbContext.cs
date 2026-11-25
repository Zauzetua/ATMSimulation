using ATMSimulation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ATMSimulation.Infraestructure.Persistence;

public sealed class AtmDbContext : DbContext
{
    public AtmDbContext(DbContextOptions<AtmDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
    public DbSet<Transaccion> Transacciones => Set<Transaccion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AtmDbContext).Assembly);
    }
}
