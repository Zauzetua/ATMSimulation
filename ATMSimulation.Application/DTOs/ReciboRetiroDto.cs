namespace ATMSimulation.Application.DTOs;

/// <summary>
/// Comprobante devuelto tras completar un retiro de efectivo.
/// </summary>
/// <param name="FolioTransaccion">Folio único de la transacción registrada.</param>
/// <param name="UltimosCuatroDigitos">Últimos 4 dígitos enmascarados del número de cuenta.</param>
/// <param name="NombreCliente">Nombre completo del titular de la cuenta.</param>
/// <param name="CantidadRetirada">Monto en efectivo entregado al cliente.</param>
/// <param name="CobroPorComision">Comisión cobrada en la operación.</param>
/// <param name="FechaHoraOperacion">Fecha y hora UTC de registro de la transacción.</param>
public sealed record ReciboRetiroDto(
    Guid FolioTransaccion,
    string UltimosCuatroDigitos,
    string NombreCliente,
    decimal CantidadRetirada,
    decimal CobroPorComision,
    DateTime FechaHoraOperacion);
