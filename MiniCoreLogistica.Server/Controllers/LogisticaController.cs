using Microsoft.AspNetCore.Mvc;
using MiniCoreLogistica.Server.Dtos;
using MiniCoreLogistica.Server.Services;

namespace MiniCoreLogistica.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LogisticaController : ControllerBase
{
    private readonly LogisticaService _logisticaService;

    public LogisticaController(LogisticaService logisticaService)
    {
        _logisticaService = logisticaService;
    }

    [HttpPost("calcular")]
    public IActionResult CalcularCostos(FiltroFechasDto filtro)
    {
        if (filtro.FechaFin < filtro.FechaInicio)
        {
            return BadRequest(new
            {
                mensaje = "La fecha fin no puede ser menor que la fecha inicio."
            });
        }

        var resultado = _logisticaService.CalcularCostos(filtro.FechaInicio, filtro.FechaFin);

        return Ok(resultado);
    }
}
