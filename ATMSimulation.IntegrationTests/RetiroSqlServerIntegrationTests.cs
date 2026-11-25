using ATMSimulation.Application.DTOs;
using ATMSimulation.Application.Exceptions;
using ATMSimulation.Application.Interfaces;
using ATMSimulation.Application.UseCases;
using ATMSimulation.Domain.Entities;
using ATMSimulation.Infraestructure.Persistence;
using ATMSimulation.Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ATMSimulation.IntegrationTests;

public sealed class RetiroSqlServerIntegrationTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture _fixture;

    public RetiroSqlServerIntegrationTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    private async Task<Guid> CrearCuentaPruebaAsync(decimal saldoInicial)
    {
        await using var context = _fixture.CrearContexto();
        var cuentaId = Guid.NewGuid();
        var numeroCuenta = $"4532{Random.Shared.Next(10000000, 99999999)}{Random.Shared.Next(1000, 9999)}";
        var cuenta = new Cuenta(cuentaId, numeroCuenta, "Titular Integración", saldoInicial);

        await context.Cuentas.AddAsync(cuenta);
        await context.SaveChangesAsync();
        return cuentaId;
    }

    [Fact]
    public async Task Rollback_ErrorAlInsertarTransaccion_NoModificaSaldoEnSqlServer()
    {
        var cuentaId = await CrearCuentaPruebaAsync(2000.00m);

        await using var context = _fixture.CrearContexto();
        var cuentaRepo = new CuentaRepository(context);
        var uow = new UnitOfWork(context);
        var servicio = new RetiroEfectivoService(
            cuentaRepo,
            new TransaccionRepositoryQueFalla(),
            uow,
            new CalculadorComisionService(30.00m));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            servicio.EjecutarRetiroAsync(new SolicitudRetiroDto(cuentaId, 400.00m, Guid.NewGuid())));

        await using var verificacionContext = _fixture.CrearContexto();
        var cuentaEnBd = await verificacionContext.Cuentas.AsNoTracking().SingleAsync(c => c.Id == cuentaId);
        Assert.Equal(2000.00m, cuentaEnBd.SaldoActual);
    }

    [Fact]
    public async Task ConcurrenciaOptimista_DosRetirosSimultaneosConMismoRowVersion_SegundoFallaConConcurrencia()
    {
        var cuentaId = await CrearCuentaPruebaAsync(2000.00m);

        // Simulamos dos peticiones que leen el mismo RowVersion antes de que la otra confirme.
        await using var ctx1 = _fixture.CrearContexto();
        await using var ctx2 = _fixture.CrearContexto();

        var cuenta1 = await ctx1.Cuentas.SingleAsync(c => c.Id == cuentaId);
        var cuenta2 = await ctx2.Cuentas.SingleAsync(c => c.Id == cuentaId);

        // Primera operación confirma exitosamente
        var (ant1, post1) = cuenta1.Debitar(600.00m, 30.00m);
        await ctx1.Transacciones.AddAsync(Transaccion.CrearRetiro(cuentaId, 600.00m, 30.00m, ant1, post1, Guid.NewGuid()));
        var uow1 = new UnitOfWork(ctx1);
        await uow1.CommitAsync();

        // Segunda operación intenta confirmar con el RowVersion obsoleto
        var (ant2, post2) = cuenta2.Debitar(600.00m, 30.00m);
        await ctx2.Transacciones.AddAsync(Transaccion.CrearRetiro(cuentaId, 600.00m, 30.00m, ant2, post2, Guid.NewGuid()));
        var uow2 = new UnitOfWork(ctx2);

        await Assert.ThrowsAsync<ConcurrenciaException>(() => uow2.CommitAsync());

        await using var verificacionContext = _fixture.CrearContexto();
        var cuentaFinal = await verificacionContext.Cuentas.AsNoTracking().SingleAsync(c => c.Id == cuentaId);
        Assert.Equal(1370.00m, cuentaFinal.SaldoActual);
    }

    [Fact]
    public async Task Idempotencia_MismaClaveDosVeces_DebitaUnaSolaVezYRetornaMismoFolio()
    {
        var cuentaId = await CrearCuentaPruebaAsync(3000.00m);
        var claveIdempotencia = Guid.NewGuid();
        var solicitud = new SolicitudRetiroDto(cuentaId, 800.00m, claveIdempotencia);

        ReciboRetiroDto recibo1;
        await using (var ctx1 = _fixture.CrearContexto())
        {
            var servicio1 = new RetiroEfectivoService(
                new CuentaRepository(ctx1),
                new TransaccionRepository(ctx1),
                new UnitOfWork(ctx1),
                new CalculadorComisionService(30.00m));

            recibo1 = await servicio1.EjecutarRetiroAsync(solicitud);
        }

        ReciboRetiroDto recibo2;
        await using (var ctx2 = _fixture.CrearContexto())
        {
            var servicio2 = new RetiroEfectivoService(
                new CuentaRepository(ctx2),
                new TransaccionRepository(ctx2),
                new UnitOfWork(ctx2),
                new CalculadorComisionService(30.00m));

            recibo2 = await servicio2.EjecutarRetiroAsync(solicitud);
        }

        Assert.Equal(recibo1.FolioTransaccion, recibo2.FolioTransaccion);

        await using var verificacionContext = _fixture.CrearContexto();
        var cuentaFinal = await verificacionContext.Cuentas.AsNoTracking().SingleAsync(c => c.Id == cuentaId);
        var cantidadTx = await verificacionContext.Transacciones.CountAsync(t => t.ClaveIdempotencia == claveIdempotencia);

        Assert.Equal(2170.00m, cuentaFinal.SaldoActual);
        Assert.Equal(1, cantidadTx);
    }

    private sealed class TransaccionRepositoryQueFalla : ITransaccionRepository
    {
        public Task<Transaccion?> ObtenerPorClaveIdempotenciaAsync(Guid claveIdempotencia, CancellationToken cancellationToken = default) =>
            Task.FromResult<Transaccion?>(null);

        public Task AgregarAsync(Transaccion transaccion, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Fallo simulado al insertar transacción.");
    }
}
