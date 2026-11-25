namespace ATMSimulation.Domain.Exceptions;

/// <summary>
/// Se lanza cuando la cuenta no se encuentra en estado operativo para realizar retiros.
/// </summary>
public sealed class CuentaNoOperativaException : DomainException
{
    public Guid CuentaId { get; }

    public CuentaNoOperativaException(Guid cuentaId, string estadoActual)
        : base($"La cuenta {cuentaId} no puede operar retiros porque su estado actual es '{estadoActual}'.")
    {
        CuentaId = cuentaId;
    }
}
