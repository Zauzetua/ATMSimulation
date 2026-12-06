namespace ATMSimulation.Application.DTOs;

/// <summary>
/// Solicitud de ejecución de retiro de efectivo.
/// </summary>
/// <param name="CuentaId">Identificador único de la cuenta a debitar.</param>
/// <param name="MontoRetiro">Monto en efectivo solicitado (debe ser positivo y múltiplo de $200.00).</param>
/// <param name="ClaveIdempotencia">Identificador único por intento de retiro para evitar cobros duplicados.</param>
public sealed record SolicitudRetiroDto(
    Guid CuentaId,
    decimal MontoRetiro,
    Guid ClaveIdempotencia);
