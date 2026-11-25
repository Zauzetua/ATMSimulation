using ATMSimulation.Application.DTOs;
using ATMSimulation.Application.Exceptions;
using ATMSimulation.Application.Interfaces;
using ATMSimulation.Domain.Entities;
using ATMSimulation.Domain.Services;

namespace ATMSimulation.Application.UseCases;

/// <summary>
/// Caso de uso que orquesta la consulta de montos, vista previa y ejecución atómica de retiros.
/// </summary>
public sealed class RetiroEfectivoService : IRetiroEfectivoService
{
    private static readonly IReadOnlyList<decimal> MontosPermitidos =
    [
        200.00m,
        400.00m,
        600.00m,
        800.00m,
        1000.00m,
        1200.00m,
        1600.00m,
        2000.00m,
        3000.00m,
        4000.00m
    ];

    private readonly ICuentaRepository _cuentaRepository;
    private readonly ITransaccionRepository _transaccionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICalculadoraComision _calculadoraComision;

    public RetiroEfectivoService(
        ICuentaRepository cuentaRepository,
        ITransaccionRepository transaccionRepository,
        IUnitOfWork unitOfWork,
        ICalculadoraComision calculadoraComision)
    {
        _cuentaRepository = cuentaRepository;
        _transaccionRepository = transaccionRepository;
        _unitOfWork = unitOfWork;
        _calculadoraComision = calculadoraComision;
    }

    public IReadOnlyList<decimal> ObtenerMontosPermitidos() => MontosPermitidos;

    public async Task<VistaPreviaRetiroDto> CalcularVistaPreviaAsync(
        Guid cuentaId,
        decimal montoSeleccionado,
        CancellationToken cancellationToken = default)
    {
        if (cuentaId == Guid.Empty)
        {
            throw new ArgumentException("El identificador de la cuenta es obligatorio.", nameof(cuentaId));
        }

        ReglasRetiro.ValidarMonto(montoSeleccionado);

        var cuenta = await _cuentaRepository.ObtenerPorIdAsync(cuentaId, cancellationToken)
            ?? throw new CuentaNoEncontradaException(cuentaId);

        cuenta.ValidarOperabilidad();

        var comision = _calculadoraComision.Calcular(montoSeleccionado);
        var totalDebitar = decimal.Round(montoSeleccionado + comision, 2, MidpointRounding.AwayFromZero);
        var saldoFinal = decimal.Round(cuenta.SaldoActual - totalDebitar, 2, MidpointRounding.AwayFromZero);
        var fondosSuficientes = ReglasRetiro.TieneFondosSuficientes(cuenta.SaldoActual, montoSeleccionado, comision);

        string? advertencia = null;
        if (!fondosSuficientes)
        {
            advertencia = cuenta.SaldoActual >= montoSeleccionado
                ? $"Tu saldo ({cuenta.SaldoActual:C2}) cubre el retiro, pero no la comisión adicional de {comision:C2} (total requerido: {totalDebitar:C2})."
                : $"Fondos insuficientes. Tu saldo actual ({cuenta.SaldoActual:C2}) es menor al total requerido ({totalDebitar:C2}).";
        }

        return new VistaPreviaRetiroDto(
            cuenta.Id,
            cuenta.NombreTitular,
            cuenta.SaldoActual,
            montoSeleccionado,
            comision,
            totalDebitar,
            saldoFinal,
            fondosSuficientes,
            advertencia);
    }

    public async Task<ReciboRetiroDto> EjecutarRetiroAsync(
        SolicitudRetiroDto solicitud,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(solicitud);

        if (solicitud.CuentaId == Guid.Empty)
        {
            throw new ArgumentException("El identificador de la cuenta es obligatorio.", nameof(solicitud));
        }

        if (solicitud.ClaveIdempotencia == Guid.Empty)
        {
            throw new ArgumentException("La clave de idempotencia es obligatoria.", nameof(solicitud));
        }

        ReglasRetiro.ValidarMonto(solicitud.MontoRetiro);

        // Idempotencia: si la misma clave ya fue procesada, se devuelve el comprobante original sin volver a debitar.
        var transaccionExistente = await _transaccionRepository.ObtenerPorClaveIdempotenciaAsync(
            solicitud.ClaveIdempotencia,
            cancellationToken);

        if (transaccionExistente is not null)
        {
            var cuentaExistente = await _cuentaRepository.ObtenerPorIdAsync(transaccionExistente.CuentaId, cancellationToken)
                ?? throw new CuentaNoEncontradaException(transaccionExistente.CuentaId);

            return MapearRecibo(Recibo.DesdeTransaccion(transaccionExistente, cuentaExistente));
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var cuenta = await _cuentaRepository.ObtenerPorIdAsync(solicitud.CuentaId, cancellationToken)
                ?? throw new CuentaNoEncontradaException(solicitud.CuentaId);

            var comision = _calculadoraComision.Calcular(solicitud.MontoRetiro);
            var (saldoAnterior, saldoPosterior) = cuenta.Debitar(solicitud.MontoRetiro, comision);

            var transaccion = Transaccion.CrearRetiro(
                cuenta.Id,
                solicitud.MontoRetiro,
                comision,
                saldoAnterior,
                saldoPosterior,
                solicitud.ClaveIdempotencia);

            await _cuentaRepository.ActualizarSaldoConcurrenciaAsync(cuenta, cancellationToken);
            await _transaccionRepository.AgregarAsync(transaccion, cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);

            var recibo = Recibo.DesdeTransaccion(transaccion, cuenta);
            return MapearRecibo(recibo);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static ReciboRetiroDto MapearRecibo(Recibo recibo) =>
        new(
            recibo.FolioTransaccion,
            recibo.UltimosCuatroDigitos,
            recibo.NombreCliente,
            recibo.CantidadRetirada,
            recibo.CobroPorComision,
            recibo.FechaHoraOperacion);
}
