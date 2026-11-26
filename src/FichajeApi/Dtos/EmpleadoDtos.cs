using System.ComponentModel.DataAnnotations;

namespace FichajeApi.Dtos;

/// <summary>Lo que la API devuelve de un empleado.</summary>
public record EmpleadoDto(int Id, string Legajo, string Nombre, string? Sector, bool Activo);

/// <summary>Datos para dar de alta un empleado.</summary>
public record CrearEmpleadoDto
{
    [Required, StringLength(10, MinimumLength = 1)]
    public required string Legajo { get; init; }

    [Required, StringLength(100, MinimumLength = 2)]
    public required string Nombre { get; init; }

    [StringLength(50)]
    public string? Sector { get; init; }
}

/// <summary>Datos para modificar un empleado (el legajo no se cambia).</summary>
public record ActualizarEmpleadoDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public required string Nombre { get; init; }

    [StringLength(50)]
    public string? Sector { get; init; }

    public bool Activo { get; init; } = true;
}
