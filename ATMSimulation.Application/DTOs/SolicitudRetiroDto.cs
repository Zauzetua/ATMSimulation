namespace ATMSimulation.Application.DTOs;

/// <summary>
/// Solicitud de ejecución de retiro de efectivo.
/// </summary>
public sealed record SolicitudRetiroDto(
    Guid CuentaId,
    decimal MontoRetiro,
    Guid ClaveIdempotencia);
