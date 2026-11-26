using FichajeApi.Dtos;
using FichajeApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FichajeApi.Controllers;

[ApiController]
[Route("api/empleados/{empleadoId:int}/fichajes")]
public class FichajesController(IFichajeService servicio) : ControllerBase
{
    /// <summary>Registra una entrada o una salida para el empleado.</summary>
    [HttpPost]
    [ProducesResponseType<FichajeDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar(int empleadoId, RegistrarFichajeDto dto)
    {
        try
        {
            var fichaje = await servicio.RegistrarAsync(empleadoId, dto.Tipo!.Value);
            return fichaje is null
                ? NotFound()
                : Created($"/api/empleados/{empleadoId}/fichajes/{fichaje.Id}", fichaje);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new ProblemDetails { Title = "Fichaje rechazado", Detail = ex.Message, Status = 409 });
        }
    }

    /// <summary>Lista los fichajes de un empleado, opcionalmente entre dos fechas (yyyy-MM-dd).</summary>
    [HttpGet]
    public async Task<IActionResult> Listar(int empleadoId, [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta)
    {
        if (desde > hasta)
            return BadRequest(new ProblemDetails { Title = "Rango inválido", Detail = "'desde' no puede ser posterior a 'hasta'.", Status = 400 });

        var fichajes = await servicio.ListarAsync(empleadoId, desde, hasta);
        return fichajes is null ? NotFound() : Ok(fichajes);
    }
}
