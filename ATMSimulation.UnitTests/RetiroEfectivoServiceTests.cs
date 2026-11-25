using ATMSimulation.Application.DTOs;
using ATMSimulation.Application.Interfaces;
using ATMSimulation.Application.UseCases;
using ATMSimulation.Domain.Entities;
using ATMSimulation.Domain.Exceptions;
using ATMSimulation.Domain.Services;
using Moq;

namespace ATMSimulation.UnitTests;

public sealed class RetiroEfectivoServiceTests
{
    private readonly Mock<ICuentaRepository> _cuentaRepoMock = new();
    private readonly Mock<ITransaccionRepository> _txRepoMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly ICalculadoraComision _calculadora = new CalculadorComisionService(30.00m);

    private RetiroEfectivoService CrearServicio() =>
        new(_cuentaRepoMock.Object, _txRepoMock.Object, _uowMock.Object, _calculadora);

    [Fact]
    public void ObtenerMontosPermitidos_TodosSonMultiplosDe200Positivos()
    {
        var servicio = CrearServicio();

        var montos = servicio.ObtenerMontosPermitidos();

        Assert.NotEmpty(montos);
        Assert.All(montos, m =>
        {
            Assert.True(m > 0m);
            Assert.Equal(0m, m % 200m);
        });
    }

    [Fact]
    public async Task CalcularVistaPreviaAsync_SaldoCubreMontoYComision_RetornaProyeccionCorrecta()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = new Cuenta(cuentaId, "4532987612344821", "Carlos Mendoza", 5000.00m);
        _cuentaRepoMock
            .Setup(r => r.ObtenerPorIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var servicio = CrearServicio();
        var vista = await servicio.CalcularVistaPreviaAsync(cuentaId, 1000.00m);

        Assert.True(vista.FondosSuficientes);
        Assert.Null(vista.MensajeAdvertencia);
        Assert.Equal(30.00m, vista.Comision);
        Assert.Equal(1030.00m, vista.TotalDebitar);
        Assert.Equal(3970.00m, vista.SaldoFinalProyectado);
    }

    [Fact]
    public async Task CalcularVistaPreviaAsync_SaldoCubreMontoPeroNoComision_MarcaFondosInsuficientesConAdvertencia()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = new Cuenta(cuentaId, "4532987612347710", "Ana López", 1000.00m);
        _cuentaRepoMock
            .Setup(r => r.ObtenerPorIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var servicio = CrearServicio();
        var vista = await servicio.CalcularVistaPreviaAsync(cuentaId, 1000.00m);

        Assert.False(vista.FondosSuficientes);
        Assert.Equal(-30.00m, vista.SaldoFinalProyectado);
        Assert.False(string.IsNullOrWhiteSpace(vista.MensajeAdvertencia));
    }

    [Theory]
    [InlineData(150)]
    [InlineData(200.50)]
    [InlineData(0)]
    [InlineData(-200)]
    public async Task CalcularVistaPreviaAsync_MontoInvalido_LanzaMontoInvalidoSinConsultarRepositorio(decimal monto)
    {
        var servicio = CrearServicio();

        await Assert.ThrowsAsync<MontoInvalidoException>(() =>
            servicio.CalcularVistaPreviaAsync(Guid.NewGuid(), monto));

        _cuentaRepoMock.Verify(
            r => r.ObtenerPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task EjecutarRetiroAsync_Valido_DebitaRegistraTransaccionYConfirma()
    {
        var cuentaId = Guid.NewGuid();
        var claveIdempotencia = Guid.NewGuid();
        var cuenta = new Cuenta(cuentaId, "4532987612344821", "Carlos Mendoza", 2000.00m);

        _txRepoMock
            .Setup(r => r.ObtenerPorClaveIdempotenciaAsync(claveIdempotencia, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaccion?)null);
        _cuentaRepoMock
            .Setup(r => r.ObtenerPorIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var servicio = CrearServicio();
        var recibo = await servicio.EjecutarRetiroAsync(new SolicitudRetiroDto(cuentaId, 1000.00m, claveIdempotencia));

        Assert.Equal("4821", recibo.UltimosCuatroDigitos);
        Assert.Equal("Carlos Mendoza", recibo.NombreCliente);
        Assert.Equal(1000.00m, recibo.CantidadRetirada);
        Assert.Equal(30.00m, recibo.CobroPorComision);
        Assert.Equal(970.00m, cuenta.SaldoActual);

        _uowMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _txRepoMock.Verify(r => r.AgregarAsync(It.IsAny<Transaccion>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EjecutarRetiroAsync_SaldoMenorAMontoMasComision_LanzaExcepcionYHaceRollback()
    {
        var cuentaId = Guid.NewGuid();
        var claveIdempotencia = Guid.NewGuid();
        var cuenta = new Cuenta(cuentaId, "4532987612347710", "Ana López", 1000.00m);

        _txRepoMock
            .Setup(r => r.ObtenerPorClaveIdempotenciaAsync(claveIdempotencia, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaccion?)null);
        _cuentaRepoMock
            .Setup(r => r.ObtenerPorIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var servicio = CrearServicio();

        await Assert.ThrowsAsync<FondosInsuficientesException>(() =>
            servicio.EjecutarRetiroAsync(new SolicitudRetiroDto(cuentaId, 1000.00m, claveIdempotencia)));

        Assert.Equal(1000.00m, cuenta.SaldoActual);
        _uowMock.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EjecutarRetiroAsync_ClaveIdempotenciaRepetida_RetornaReciboExistenteSinDebitar()
    {
        var cuentaId = Guid.NewGuid();
        var claveIdempotencia = Guid.NewGuid();
        var cuenta = new Cuenta(cuentaId, "4532987612344821", "Carlos Mendoza", 3970.00m);
        var transaccionPrevia = Transaccion.CrearRetiro(
            cuentaId,
            1000.00m,
            30.00m,
            5000.00m,
            3970.00m,
            claveIdempotencia);

        _txRepoMock
            .Setup(r => r.ObtenerPorClaveIdempotenciaAsync(claveIdempotencia, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaccionPrevia);
        _cuentaRepoMock
            .Setup(r => r.ObtenerPorIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var servicio = CrearServicio();
        var recibo = await servicio.EjecutarRetiroAsync(new SolicitudRetiroDto(cuentaId, 1000.00m, claveIdempotencia));

        Assert.Equal(transaccionPrevia.Id, recibo.FolioTransaccion);
        Assert.Equal(3970.00m, cuenta.SaldoActual);
        _uowMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _uowMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
