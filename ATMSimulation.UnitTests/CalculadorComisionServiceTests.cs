using ATMSimulation.Application.UseCases;
using ATMSimulation.Domain.Exceptions;

namespace ATMSimulation.UnitTests;

public sealed class CalculadorComisionServiceTests
{
    [Theory]
    [InlineData(200)]
    [InlineData(400)]
    [InlineData(1000)]
    [InlineData(4000)]
    public void Calcular_MontoMultiploDe200_RetornaTarifaVigente(decimal monto)
    {
        var calculador = new CalculadorComisionService();

        var comision = calculador.Calcular(monto);

        Assert.Equal(CalculadorComisionService.TarifaFijaPorDefecto, comision);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-200)]
    [InlineData(100)]
    [InlineData(150)]
    [InlineData(200.50)]
    public void Calcular_MontoNoMultiploDe200ONoPositivo_LanzaMontoInvalidoException(decimal montoInvalido)
    {
        var calculador = new CalculadorComisionService();

        Assert.Throws<MontoInvalidoException>(() => calculador.Calcular(montoInvalido));
    }

    [Fact]
    public void Constructor_TarifaNegativa_LanzaArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CalculadorComisionService(-1m));
    }
}
