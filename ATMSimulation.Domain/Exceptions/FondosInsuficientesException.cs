namespace ATMSimulation.Domain.Exceptions;

/// <summary>
/// Se lanza cuando el saldo de la cuenta no cubre el monto solicitado más la comisión aplicable.
/// </summary>
public sealed class FondosInsuficientesException : DomainException
{
    public decimal SaldoDisponible { get; }
    public decimal MontoSolicitado { get; }
    public decimal Comision { get; }
    public decimal TotalRequerido { get; }

    public FondosInsuficientesException(decimal saldoDisponible, decimal montoSolicitado, decimal comision)
        : base($"Fondos insuficientes. Saldo disponible: {saldoDisponible:C2}; total requerido (retiro {montoSolicitado:C2} + comisión {comision:C2}): {montoSolicitado + comision:C2}.")
    {
        SaldoDisponible = saldoDisponible;
        MontoSolicitado = montoSolicitado;
        Comision = comision;
        TotalRequerido = montoSolicitado + comision;
    }
}
