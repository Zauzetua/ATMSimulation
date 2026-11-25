namespace ATMSimulation.Domain.Exceptions;

/// <summary>
/// Se lanza cuando el monto solicitado no es positivo o no es múltiplo de $200.00.
/// </summary>
public sealed class MontoInvalidoException : DomainException
{
    public decimal MontoSolicitado { get; }

    public MontoInvalidoException(decimal montoSolicitado)
        : base($"El monto {montoSolicitado:C2} es inválido. Debe ser mayor a cero y múltiplo exacto de $200.00.")
    {
        MontoSolicitado = montoSolicitado;
    }

    public MontoInvalidoException(decimal montoSolicitado, string mensaje)
        : base(mensaje)
    {
        MontoSolicitado = montoSolicitado;
    }
}
