using ATMSimulation.Domain.Services;

namespace ATMSimulation.Application.UseCases;

/// <summary>
/// Implementación desacoplada de la política de comisiones por retiro en ATM.
/// </summary>
public sealed class CalculadorComisionService : ICalculadoraComision
{
    public const decimal TarifaFijaPorDefecto = 30.00m;

    private readonly decimal _tarifaFija;

    public CalculadorComisionService(decimal tarifaFija = TarifaFijaPorDefecto)
    {
        if (tarifaFija < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(tarifaFija), "La tarifa de comisión no puede ser negativa.");
        }

        _tarifaFija = decimal.Round(tarifaFija, 2, MidpointRounding.AwayFromZero);
    }

    public decimal Calcular(decimal montoRetiro)
    {
        ReglasRetiro.ValidarMonto(montoRetiro);
        return _tarifaFija;
    }
}
