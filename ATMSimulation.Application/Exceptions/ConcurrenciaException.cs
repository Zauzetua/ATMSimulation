namespace ATMSimulation.Application.Exceptions;

public sealed class ConcurrenciaException : Exception
{
    public ConcurrenciaException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
