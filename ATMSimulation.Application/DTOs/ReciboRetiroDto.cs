namespace ATMSimulation.Application.DTOs;

/// <summary>
/// Comprobante devuelto tras completar un retiro de efectivo.
/// </summary>
public sealed record ReciboRetiroDto(
    Guid FolioTransaccion,
    string UltimosCuatroDigitos,
    string NombreCliente,
    decimal CantidadRetirada,
    decimal CobroPorComision,
    DateTime FechaHoraOperacion);
