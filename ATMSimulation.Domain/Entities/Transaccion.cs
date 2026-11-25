using ATMSimulation.Domain.Services;

namespace ATMSimulation.Domain.Entities;

public enum TipoTransaccion
{
    Retiro = 1
}

/// <summary>
/// Registro inmutable de una operación financiera realizada sobre una cuenta.
/// </summary>
public class Transaccion
{
    public Guid Id { get; private set; }
    public Guid CuentaId { get; private set; }
    public TipoTransaccion Tipo { get; private set; }
    public decimal MontoRetirado { get; private set; }
    public decimal ComisionCobrada { get; private set; }
    public decimal MontoTotalDebitado { get; private set; }
    public decimal SaldoAnterior { get; private set; }
    public decimal SaldoPosterior { get; private set; }
    public DateTime FechaUtc { get; private set; }
    public Guid ClaveIdempotencia { get; private set; }

    private Transaccion() { }

    private Transaccion(
        Guid id,
        Guid cuentaId,
        TipoTransaccion tipo,
        decimal montoRetirado,
        decimal comisionCobrada,
        decimal saldoAnterior,
        decimal saldoPosterior,
        DateTime fechaUtc,
        Guid claveIdempotencia)
    {
        Id = id;
        CuentaId = cuentaId;
        Tipo = tipo;
        MontoRetirado = decimal.Round(montoRetirado, 2, MidpointRounding.AwayFromZero);
        ComisionCobrada = decimal.Round(comisionCobrada, 2, MidpointRounding.AwayFromZero);
        MontoTotalDebitado = decimal.Round(montoRetirado + comisionCobrada, 2, MidpointRounding.AwayFromZero);
        SaldoAnterior = decimal.Round(saldoAnterior, 2, MidpointRounding.AwayFromZero);
        SaldoPosterior = decimal.Round(saldoPosterior, 2, MidpointRounding.AwayFromZero);
        FechaUtc = fechaUtc;
        ClaveIdempotencia = claveIdempotencia;
    }

    public static Transaccion CrearRetiro(
        Guid cuentaId,
        decimal montoRetirado,
        decimal comisionCobrada,
        decimal saldoAnterior,
        decimal saldoPosterior,
        Guid claveIdempotencia,
        DateTime? fechaUtc = null)
    {
        if (cuentaId == Guid.Empty)
            throw new ArgumentException("El identificador de la cuenta es obligatorio.", nameof(cuentaId));
        if (claveIdempotencia == Guid.Empty)
            throw new ArgumentException("La clave de idempotencia es obligatoria.", nameof(claveIdempotencia));

        ReglasRetiro.ValidarMonto(montoRetirado);

        if (comisionCobrada < 0m)
            throw new ArgumentOutOfRangeException(nameof(comisionCobrada), "La comisión no puede ser negativa.");
        if (saldoPosterior < 0m)
            throw new ArgumentOutOfRangeException(nameof(saldoPosterior), "El saldo posterior no puede ser negativo.");

        return new Transaccion(
            Guid.NewGuid(),
            cuentaId,
            TipoTransaccion.Retiro,
            montoRetirado,
            comisionCobrada,
            saldoAnterior,
            saldoPosterior,
            fechaUtc ?? DateTime.UtcNow,
            claveIdempotencia);
    }
}
