using ATMSimulation.Domain.Exceptions;
using ATMSimulation.Domain.Services;

namespace ATMSimulation.Domain.Entities;

public enum EstadoCuenta
{
    Activa = 1,
    Bloqueada = 2,
    Inactiva = 3
}

/// <summary>
/// Entidad de dominio que representa una cuenta bancaria susceptible de retiros en ATM.
/// </summary>
public class Cuenta
{
    public Guid Id { get; private set; }
    public string NumeroCuenta { get; private set; } = string.Empty;
    public string NombreTitular { get; private set; } = string.Empty;
    public decimal SaldoActual { get; private set; }
    public EstadoCuenta Estado { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    private Cuenta() { }

    public Cuenta(Guid id, string numeroCuenta, string nombreTitular, decimal saldoInicial, EstadoCuenta estado = EstadoCuenta.Activa)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador de la cuenta no puede estar vacío.", nameof(id));
        if (string.IsNullOrWhiteSpace(numeroCuenta))
            throw new ArgumentException("El número de cuenta es obligatorio.", nameof(numeroCuenta));
        if (string.IsNullOrWhiteSpace(nombreTitular))
            throw new ArgumentException("El nombre del titular es obligatorio.", nameof(nombreTitular));
        if (saldoInicial < 0m)
            throw new ArgumentOutOfRangeException(nameof(saldoInicial), "El saldo inicial no puede ser negativo.");

        Id = id;
        NumeroCuenta = numeroCuenta.Trim();
        NombreTitular = nombreTitular.Trim();
        SaldoActual = decimal.Round(saldoInicial, 2, MidpointRounding.AwayFromZero);
        Estado = estado;
    }

    /// <summary>
    /// Devuelve los últimos 4 dígitos del número de cuenta de forma segura.
    /// </summary>
    public string ObtenerUltimosCuatroDigitos()
    {
        var limpio = NumeroCuenta.Trim();
        return limpio.Length <= 4 ? limpio : limpio[^4..];
    }

    /// <summary>
    /// Verifica que la cuenta esté activa para operar.
    /// </summary>
    public void ValidarOperabilidad()
    {
        if (Estado != EstadoCuenta.Activa)
        {
            throw new CuentaNoOperativaException(Id, Estado.ToString());
        }
    }

    /// <summary>
    /// Valida las invariantes del retiro (cuenta activa, múltiplo de $200.00 y saldo >= monto + comisión).
    /// </summary>
    public void ValidarRetiro(decimal montoRetiro, decimal comision)
    {
        ValidarOperabilidad();
        ReglasRetiro.ValidarMonto(montoRetiro);

        if (comision < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(comision), "La comisión no puede ser negativa.");
        }

        if (!ReglasRetiro.TieneFondosSuficientes(SaldoActual, montoRetiro, comision))
        {
            throw new FondosInsuficientesException(SaldoActual, montoRetiro, comision);
        }
    }

    /// <summary>
    /// Debita el monto de retiro más la comisión y retorna los saldos anterior y posterior.
    /// </summary>
    public (decimal SaldoAnterior, decimal SaldoPosterior) Debitar(decimal montoRetiro, decimal comision)
    {
        ValidarRetiro(montoRetiro, comision);

        var saldoAnterior = SaldoActual;
        var totalDebitar = decimal.Round(montoRetiro + comision, 2, MidpointRounding.AwayFromZero);
        SaldoActual = decimal.Round(SaldoActual - totalDebitar, 2, MidpointRounding.AwayFromZero);

        return (saldoAnterior, SaldoActual);
    }
}
