using ATMSimulation.Application.Interfaces;
using ATMSimulation.Domain.Entities;
using ATMSimulation.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ATMSimulation.Infraestructure.Repositories;

public sealed class TransaccionRepository : ITransaccionRepository
{
    private readonly AtmDbContext _dbContext;

    public TransaccionRepository(AtmDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Transaccion?> ObtenerPorClaveIdempotenciaAsync(Guid claveIdempotencia, CancellationToken cancellationToken = default) =>
        _dbContext.Transacciones
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ClaveIdempotencia == claveIdempotencia, cancellationToken);

    public async Task AgregarAsync(Transaccion transaccion, CancellationToken cancellationToken = default)
    {
        await _dbContext.Transacciones.AddAsync(transaccion, cancellationToken);
    }
}
