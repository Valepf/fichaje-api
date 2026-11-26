using FichajeApi.Dtos;
using FichajeApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FichajeApi.Controllers;

[ApiController]
[Route("api/empleados")]
public class EmpleadosController(IEmpleadoService servicio) : ControllerBase
{
    /// <summary>Lista los empleados. Por defecto, solo los activos.</summary>
    [HttpGet]
    public async Task<ActionResult<List<EmpleadoDto>>> Listar([FromQuery] bool soloActivos = true)
        => Ok(await servicio.ListarAsync(soloActivos));

    /// <summary>Obtiene un empleado por id.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var empleado = await servicio.ObtenerAsync(id);
        return empleado is null ? NotFound() : Ok(empleado);
    }

    /// <summary>Da de alta un empleado.</summary>
    [HttpPost]
    [ProducesResponseType<EmpleadoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear(CrearEmpleadoDto dto)
    {
        // Con [ApiController], si ModelState no es válido (Data Annotations)
        // ASP.NET Core devuelve 400 automáticamente antes de llegar acá.
        try
        {
            var creado = await servicio.CrearAsync(dto);
            return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
        }
        catch (ReglaNegocioException ex)
        {
            return Conflict(new ProblemDetails { Title = "Conflicto", Detail = ex.Message, Status = 409 });
        }
    }

    /// <summary>Modifica nombre, sector o estado de un empleado.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarEmpleadoDto dto)
    {
        var actualizado = await servicio.ActualizarAsync(id, dto);
        return actualizado is null ? NotFound() : Ok(actualizado);
    }

    /// <summary>Baja lógica: el empleado queda inactivo.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DarDeBaja(int id)
        => await servicio.DarDeBajaAsync(id) ? NoContent() : NotFound();
}
