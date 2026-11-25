using ATMSimulation.Application.DTOs;
using ATMSimulation.Application.Exceptions;
using ATMSimulation.Application.Interfaces;
using ATMSimulation.Domain.Exceptions;
using ATMSimulation.Infraestructure.Persistence.Seed;
using ATMSimulation.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ATMSimulation.Web.Controllers;

[Route("Retiro")]
public sealed class RetiroController : Controller
{
    private readonly IRetiroEfectivoService _retiroService;

    public RetiroController(IRetiroEfectivoService retiroService)
    {
        _retiroService = retiroService;
    }

    [HttpGet("")]
    [HttpGet("Index")]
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

    [HttpGet("VistaPrevia")]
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

    [HttpPost("Confirmar")]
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
