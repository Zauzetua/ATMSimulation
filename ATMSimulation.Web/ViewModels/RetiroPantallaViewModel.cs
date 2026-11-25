using ATMSimulation.Application.DTOs;

namespace ATMSimulation.Web.ViewModels;

public sealed class RetiroPantallaViewModel
{
    public Guid CuentaId { get; init; }
    public IReadOnlyList<MontoDisponibleDto> MontosDisponibles { get; init; } = [];
}
