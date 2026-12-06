namespace ATMSimulation.Application.DTOs;

/// <summary>
/// Proyección del estado de cuenta previa a confirmar el retiro.
/// </summary>
/// <param name="CuentaId">Identificador único de la cuenta consultada.</param>
/// <param name="NombreTitular">Nombre completo del titular de la cuenta.</param>
/// <param name="SaldoActual">Saldo disponible antes de realizar el retiro.</param>
/// <param name="MontoRetiro">Cantidad de efectivo solicitada (múltiplo de $200.00).</param>
/// <param name="Comision">Comisión aplicada por el servicio de cálculo.</param>
/// <param name="TotalDebitar">Suma exacta de <paramref name="MontoRetiro"/> más <paramref name="Comision"/>.</param>
/// <param name="SaldoFinalProyectado">Saldo resultante proyectado tras el débito.</param>
/// <param name="FondosSuficientes">Indica si el saldo actual cubre el total a debitar.</param>
/// <param name="MensajeAdvertencia">Mensaje explicativo cuando los fondos no cubren monto y/o comisión.</param>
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
