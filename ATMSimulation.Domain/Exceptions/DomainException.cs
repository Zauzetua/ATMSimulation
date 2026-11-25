namespace ATMSimulation.Domain.Exceptions;

/// <summary>
/// Excepción base para violaciones de reglas e invariantes del dominio.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }
}
