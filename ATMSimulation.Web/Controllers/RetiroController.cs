using ATMSimulation.Application.DTOs;
using ATMSimulation.Application.Exceptions;
using ATMSimulation.Application.Interfaces;
using ATMSimulation.Domain.Exceptions;
using ATMSimulation.Infraestructure.Persistence.Seed;
using ATMSimulation.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ATMSimulation.Web.Controllers;

/// <summary>
/// Controlador web y API REST para el caso de uso de retiro de efectivo en ATM.
/// </summary>
[Route("Retiro")]
public sealed class RetiroController : Controller
{
    private readonly IRetiroEfectivoService _retiroService;

    public RetiroController(IRetiroEfectivoService retiroService)
    {
        _retiroService = retiroService;
    }

    /// <summary>
    /// Carga la pantalla dividida inicial del ATM con la lista de montos permitidos.
    /// </summary>
    [HttpGet("")]
    [HttpGet("Index")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult Index(Guid? cuentaId = null)
    {
        var montos = _retiroService
            .ObtenerMontosPermitidos()
            .Select(m => new MontoDisponibleDto(m))
            .ToList();

        var viewModel = new RetiroPantallaViewModel
        {
            CuentaId = cuentaId is { } id && id != Guid.Empty ? id : AtmDbSeeder.CuentaPrincipalId,
            MontosDisponibles = montos
        };

        return View(viewModel);
    }

    /// <summary>
    /// Calcula la vista previa del estado de cuenta para un monto seleccionado sin alterar el saldo.
    /// </summary>
    /// <param name="cuentaId">Identificador de la cuenta (si se omite o es vacío, usa la cuenta principal semilla).</param>
    /// <param name="monto">Monto a retirar en múltiplos exactos de $200.00.</param>
    /// <param name="cancellationToken">Token de cancelación HTTP.</param>
    /// <returns>Proyección financiera con saldo actual, comisión y saldo final proyectado.</returns>
    [HttpGet("VistaPrevia")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(VistaPreviaRetiroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VistaPrevia(
        [FromQuery] Guid cuentaId,
        [FromQuery] decimal monto,
        CancellationToken cancellationToken)
    {
        var cuentaEfectiva = cuentaId != Guid.Empty ? cuentaId : AtmDbSeeder.CuentaPrincipalId;

        try
        {
            var vistaPrevia = await _retiroService.CalcularVistaPreviaAsync(
                cuentaEfectiva,
                monto,
                cancellationToken);

            return Ok(vistaPrevia);
        }
        catch (CuentaNoEncontradaException ex)
        {
            return NotFound(new { error = ex.Message, codigo = "CUENTA_NO_ENCONTRADA" });
        }
        catch (CuentaNoOperativaException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "CUENTA_NO_OPERATIVA" });
        }
        catch (MontoInvalidoException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "MONTO_INVALIDO" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "SOLICITUD_INVALIDA" });
        }
    }

    [HttpGet("VistaPreviaParcial")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> VistaPreviaParcial(
        [FromQuery] Guid cuentaId,
        [FromQuery] decimal monto,
        CancellationToken cancellationToken)
    {
        var cuentaEfectiva = cuentaId != Guid.Empty ? cuentaId : AtmDbSeeder.CuentaPrincipalId;

        try
        {
            var vistaPrevia = await _retiroService.CalcularVistaPreviaAsync(
                cuentaEfectiva,
                monto,
                cancellationToken);

            return PartialView("_VistaPreviaCuenta", vistaPrevia);
        }
        catch (CuentaNoEncontradaException ex)
        {
            return NotFound(new { error = ex.Message, codigo = "CUENTA_NO_ENCONTRADA" });
        }
        catch (CuentaNoOperativaException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "CUENTA_NO_OPERATIVA" });
        }
        catch (MontoInvalidoException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "MONTO_INVALIDO" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "SOLICITUD_INVALIDA" });
        }
    }

    /// <summary>
    /// Ejecuta de forma atómica e idempotente el retiro de efectivo y devuelve el comprobante.
    /// </summary>
    /// <param name="solicitud">Datos del retiro: cuenta, monto y clave de idempotencia.</param>
    /// <param name="cancellationToken">Token de cancelación HTTP.</param>
    /// <returns>Recibo del retiro con folio, últimos 4 dígitos, monto y comisión cobrada.</returns>
    [HttpPost("Confirmar")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ReciboRetiroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Confirmar(
        [FromBody] SolicitudRetiroDto? solicitud,
        CancellationToken cancellationToken)
    {
        if (solicitud is null)
        {
            return BadRequest(new { error = "El cuerpo de la solicitud es obligatorio.", codigo = "SOLICITUD_INVALIDA" });
        }

        try
        {
            var recibo = await _retiroService.EjecutarRetiroAsync(solicitud, cancellationToken);
            return Ok(recibo);
        }
        catch (CuentaNoEncontradaException ex)
        {
            return NotFound(new { error = ex.Message, codigo = "CUENTA_NO_ENCONTRADA" });
        }
        catch (ConcurrenciaException ex)
        {
            return Conflict(new { error = ex.Message, codigo = "CONFLICTO_CONCURRENCIA" });
        }
        catch (FondosInsuficientesException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "FONDOS_INSUFICIENTES" });
        }
        catch (CuentaNoOperativaException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "CUENTA_NO_OPERATIVA" });
        }
        catch (MontoInvalidoException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "MONTO_INVALIDO" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "SOLICITUD_INVALIDA" });
        }
    }

    [HttpPost("ConfirmarParcial")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> ConfirmarParcial(
        [FromBody] SolicitudRetiroDto? solicitud,
        CancellationToken cancellationToken)
    {
        if (solicitud is null)
        {
            return BadRequest(new { error = "El cuerpo de la solicitud es obligatorio.", codigo = "SOLICITUD_INVALIDA" });
        }

        try
        {
            var recibo = await _retiroService.EjecutarRetiroAsync(solicitud, cancellationToken);
            return PartialView("_ReciboRetiro", recibo);
        }
        catch (CuentaNoEncontradaException ex)
        {
            return NotFound(new { error = ex.Message, codigo = "CUENTA_NO_ENCONTRADA" });
        }
        catch (ConcurrenciaException ex)
        {
            return Conflict(new { error = ex.Message, codigo = "CONFLICTO_CONCURRENCIA" });
        }
        catch (FondosInsuficientesException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "FONDOS_INSUFICIENTES" });
        }
        catch (CuentaNoOperativaException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "CUENTA_NO_OPERATIVA" });
        }
        catch (MontoInvalidoException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "MONTO_INVALIDO" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message, codigo = "SOLICITUD_INVALIDA" });
        }
    }
}
