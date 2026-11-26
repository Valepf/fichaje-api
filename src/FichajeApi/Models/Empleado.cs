namespace FichajeApi.Models;

/// <summary>Persona que registra sus entradas y salidas.</summary>
public class Empleado
{
    public int Id { get; set; }

    /// <summary>Número de legajo; único por empleado.</summary>
    public required string Legajo { get; set; }

    public required string Nombre { get; set; }

    public string? Sector { get; set; }

    /// <summary>Las bajas son lógicas: el empleado se desactiva, no se borra.</summary>
    public bool Activo { get; set; } = true;

    public List<Fichaje> Fichajes { get; set; } = [];
}
