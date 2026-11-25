namespace ATMSimulation.Application.Exceptions;

public sealed class CuentaNoEncontradaException : Exception
{
    public Guid CuentaId { get; }

    public CuentaNoEncontradaException(Guid cuentaId)
        : base($"No se encontró la cuenta con identificador '{cuentaId}'.")
    {
        CuentaId = cuentaId;
    }
}
