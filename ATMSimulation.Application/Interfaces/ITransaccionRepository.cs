using ATMSimulation.Domain.Entities;

namespace ATMSimulation.Application.Interfaces;

public interface ITransaccionRepository
{
    Task<Transaccion?> ObtenerPorClaveIdempotenciaAsync(Guid claveIdempotencia, CancellationToken cancellationToken = default);
    Task AgregarAsync(Transaccion transaccion, CancellationToken cancellationToken = default);
}
