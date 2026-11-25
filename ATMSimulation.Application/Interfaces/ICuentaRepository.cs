using ATMSimulation.Domain.Entities;

namespace ATMSimulation.Application.Interfaces;

public interface ICuentaRepository
{
    Task<Cuenta?> ObtenerPorIdAsync(Guid cuentaId, CancellationToken cancellationToken = default);
    Task ActualizarSaldoConcurrenciaAsync(Cuenta cuenta, CancellationToken cancellationToken = default);
}
