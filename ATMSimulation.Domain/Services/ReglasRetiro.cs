using ATMSimulation.Domain.Exceptions;

namespace ATMSimulation.Domain.Services;

/// <summary>
/// Invariantes y reglas puras de validación para retiros de efectivo.
/// </summary>
public static class ReglasRetiro
{
    public const decimal MultiploPermitido = 200.00m;

    /// <summary>
    /// Verifica si el monto es mayor que cero y múltiplo exacto de $200.00.
    /// </summary>
    public static bool EsMontoValido(decimal monto) =>
        monto > 0m && monto % MultiploPermitido == 0m;

    /// <summary>
    /// Valida que el monto cumpla la regla de denominación; de lo contrario lanza <see cref="MontoInvalidoException"/>.
    /// </summary>
    public static void ValidarMonto(decimal monto)
    {
        if (!EsMontoValido(monto))
        {
            throw new MontoInvalidoException(monto);
        }
    }

    /// <summary>
    /// Verifica si el saldo disponible cubre la suma exacta del monto solicitado más la comisión.
    /// </summary>
    public static bool TieneFondosSuficientes(decimal saldoDisponible, decimal montoRetiro, decimal comision) =>
        saldoDisponible >= decimal.Round(montoRetiro + comision, 2, MidpointRounding.AwayFromZero);
}
