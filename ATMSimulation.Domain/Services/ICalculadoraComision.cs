namespace ATMSimulation.Domain.Services;

/// <summary>
/// Contrato puro de dominio para el cálculo de comisiones por retiro de efectivo.
/// </summary>
public interface ICalculadoraComision
{
    /// <summary>
    /// Calcula la comisión aplicable para un monto de retiro válido.
    /// </summary>
    decimal Calcular(decimal montoRetiro);
}
