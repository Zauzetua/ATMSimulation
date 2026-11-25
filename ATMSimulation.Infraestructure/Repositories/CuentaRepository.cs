using ATMSimulation.Application.Interfaces;
using ATMSimulation.Domain.Entities;
using ATMSimulation.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ATMSimulation.Infraestructure.Repositories;

public sealed class CuentaRepository : ICuentaRepository
{
    private readonly AtmDbContext _dbContext;

    public CuentaRepository(AtmDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Cuenta?> ObtenerPorIdAsync(Guid cuentaId, CancellationToken cancellationToken = default) =>
        _dbContext.Cuentas.FirstOrDefaultAsync(c => c.Id == cuentaId, cancellationToken);

    public Task ActualizarSaldoConcurrenciaAsync(Cuenta cuenta, CancellationToken cancellationToken = default)
    {
        // Si la entidad ya está rastreada por EF Core, su RowVersion original se conserva para validar concurrencia.
        if (_dbContext.Entry(cuenta).State == EntityState.Detached)
        {
            _dbContext.Cuentas.Update(cuenta);
        }

        return Task.CompletedTask;
    }
}
