using ATMSimulation.Application.DTOs;

namespace ATMSimulation.Application.Interfaces;

public interface IRetiroEfectivoService
{
    IReadOnlyList<decimal> ObtenerMontosPermitidos();
    Task<VistaPreviaRetiroDto> CalcularVistaPreviaAsync(Guid cuentaId, decimal montoSeleccionado, CancellationToken cancellationToken = default);
    Task<ReciboRetiroDto> EjecutarRetiroAsync(SolicitudRetiroDto solicitud, CancellationToken cancellationToken = default);
}
