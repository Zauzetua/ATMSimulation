namespace ATMSimulation.Domain.Entities;

/// <summary>
/// Modelo de salida que representa el comprobante de un retiro exitoso.
/// </summary>
public sealed class Recibo
{
    public Guid FolioTransaccion { get; }
    public string UltimosCuatroDigitos { get; }
    public string NombreCliente { get; }
    public decimal CantidadRetirada { get; }
    public decimal CobroPorComision { get; }
    public DateTime FechaHoraOperacion { get; }

    public Recibo(
        Guid folioTransaccion,
        string ultimosCuatroDigitos,
        string nombreCliente,
        decimal cantidadRetirada,
        decimal cobroPorComision,
        DateTime fechaHoraOperacion)
    {
        FolioTransaccion = folioTransaccion;
        UltimosCuatroDigitos = ultimosCuatroDigitos;
        NombreCliente = nombreCliente;
        CantidadRetirada = cantidadRetirada;
        CobroPorComision = cobroPorComision;
        FechaHoraOperacion = fechaHoraOperacion;
    }

    public static Recibo DesdeTransaccion(Transaccion transaccion, Cuenta cuenta)
    {
        ArgumentNullException.ThrowIfNull(transaccion);
        ArgumentNullException.ThrowIfNull(cuenta);

        return new Recibo(
            transaccion.Id,
            cuenta.ObtenerUltimosCuatroDigitos(),
            cuenta.NombreTitular,
            transaccion.MontoRetirado,
            transaccion.ComisionCobrada,
            transaccion.FechaUtc);
    }
}
