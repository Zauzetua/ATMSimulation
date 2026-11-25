using ATMSimulation.Domain.Entities;
using ATMSimulation.Domain.Exceptions;

namespace ATMSimulation.UnitTests;

public sealed class CuentaDomainTests
{
    [Fact]
    public void ObtenerUltimosCuatroDigitos_NumeroCompleto_DevuelveSoloCuatroDigitos()
    {
        var cuenta = new Cuenta(Guid.NewGuid(), "4532987612344821", "Carlos Mendoza", 5000m);

        Assert.Equal("4821", cuenta.ObtenerUltimosCuatroDigitos());
    }

    [Fact]
    public void ObtenerUltimosCuatroDigitos_NumeroCorto_NoFallaYDevuelveValorSeguro()
    {
        var cuenta = new Cuenta(Guid.NewGuid(), "12", "Titular Corto", 500m);

        Assert.Equal("12", cuenta.ObtenerUltimosCuatroDigitos());
    }

    [Fact]
    public void Debitar_SaldoExactoParaMontoMasComision_DejaSaldoEnCero()
    {
        var cuenta = new Cuenta(Guid.NewGuid(), "4532987612349035", "Luis Torres", 1030.00m);

        var (anterior, posterior) = cuenta.Debitar(1000.00m, 30.00m);

        Assert.Equal(1030.00m, anterior);
        Assert.Equal(0.00m, posterior);
        Assert.Equal(0.00m, cuenta.SaldoActual);
    }

    [Fact]
    public void Debitar_SaldoCubreMontoPeroNoComision_LanzaFondosInsuficientesYNoAlteraSaldo()
    {
        var cuenta = new Cuenta(Guid.NewGuid(), "4532987612347710", "Ana López", 1000.00m);

        Assert.Throws<FondosInsuficientesException>(() => cuenta.Debitar(1000.00m, 30.00m));
        Assert.Equal(1000.00m, cuenta.SaldoActual);
    }

    [Theory]
    [InlineData(EstadoCuenta.Bloqueada)]
    [InlineData(EstadoCuenta.Inactiva)]
    public void Debitar_CuentaNoActiva_LanzaCuentaNoOperativaException(EstadoCuenta estado)
    {
        var cuenta = new Cuenta(Guid.NewGuid(), "4532987612340099", "María Gómez", 1500.00m, estado);

        Assert.Throws<CuentaNoOperativaException>(() => cuenta.Debitar(200.00m, 30.00m));
    }
}
