using ATMSimulation.Application.DTOs;

namespace ATMSimulation.Application.Interfaces;

/// <summary>
/// Contrato de aplicación para orquestar el caso de uso de retiro de efectivo en ATM.
/// </summary>
public interface IRetiroEfectivoService
{
    /// <summary>
    /// Obtiene el catálogo de montos permitidos en múltiplos exactos de $200.00.
    /// </summary>
    /// <returns>Lista de montos válidos para mostrar en el selector.</returns>
    IReadOnlyList<decimal> ObtenerMontosPermitidos();

    /// <summary>
    /// Calcula la vista previa del estado de cuenta aplicando la comisión vigente sin modificar el saldo.
    /// </summary>
    /// <param name="cuentaId">Identificador único de la cuenta.</param>
    /// <param name="montoSeleccionado">Monto solicitado en efectivo (múltiplo de $200.00).</param>
    /// <param name="cancellationToken">Token de cancelación de la operación asíncrona.</param>
    /// <returns>Proyección con saldo actual, comisión, total a debitar y saldo final proyectado.</returns>
    Task<VistaPreviaRetiroDto> CalcularVistaPreviaAsync(Guid cuentaId, decimal montoSeleccionado, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ejecuta de forma atómica e idempotente el retiro de efectivo y genera el comprobante.
    /// </summary>
    /// <param name="solicitud">Datos de la solicitud incluyendo cuenta, monto y clave de idempotencia.</param>
    /// <param name="cancellationToken">Token de cancelación de la operación asíncrona.</param>
    /// <returns>Comprobante de retiro con los últimos 4 dígitos de la cuenta.</returns>
    Task<ReciboRetiroDto> EjecutarRetiroAsync(SolicitudRetiroDto solicitud, CancellationToken cancellationToken = default);
}
