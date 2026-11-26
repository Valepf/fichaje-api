namespace FichajeApi.Models;

public enum TipoFichaje
{
    Entrada,
    Salida
}

/// <summary>Un registro del reloj de fichaje.</summary>
public class Fichaje
{
    public int Id { get; set; }

    public int EmpleadoId { get; set; }

    public Empleado? Empleado { get; set; }

    public TipoFichaje Tipo { get; set; }

    /// <summary>Fecha y hora en UTC.</summary>
    public DateTime FechaHora { get; set; }
}
