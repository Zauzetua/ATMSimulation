namespace ATMSimulation.Application.DTOs;

/// <summary>
/// Proyección del estado de cuenta previa a confirmar el retiro.
/// </summary>
public sealed record VistaPreviaRetiroDto(
    Guid CuentaId,
    string NombreTitular,
    decimal SaldoActual,
    decimal MontoRetiro,
    decimal Comision,
    decimal TotalDebitar,
    decimal SaldoFinalProyectado,
    bool FondosSuficientes,
    string? MensajeAdvertencia = null);
