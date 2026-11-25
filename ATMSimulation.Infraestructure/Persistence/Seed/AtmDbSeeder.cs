using ATMSimulation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ATMSimulation.Infraestructure.Persistence.Seed;

/// <summary>
/// Datos semilla idempotentes para pruebas de retiros y casos borde.
/// </summary>
public static class AtmDbSeeder
{
    public static readonly Guid CuentaPrincipalId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid CuentaSinComisionSuficienteId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid CuentaSaldoExactoId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid CuentaBloqueadaId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public static async Task SeedAsync(AtmDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Cuentas.AnyAsync(cancellationToken))
        {
            return;
        }

        var cuentas = new[]
        {
            new Cuenta(CuentaPrincipalId, "4532987612344821", "Carlos Mendoza Rivera", 5000.00m, EstadoCuenta.Activa),
            new Cuenta(CuentaSinComisionSuficienteId, "4532987612347710", "Ana Sofía López", 1000.00m, EstadoCuenta.Activa),
            new Cuenta(CuentaSaldoExactoId, "4532987612349035", "Luis Fernando Torres", 1030.00m, EstadoCuenta.Activa),
            new Cuenta(CuentaBloqueadaId, "4532987612340099", "María Elena Gómez", 1500.00m, EstadoCuenta.Bloqueada)
        };

        await context.Cuentas.AddRangeAsync(cuentas, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
