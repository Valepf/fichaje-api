namespace FichajeApi.Options;

/// <summary>Configuración tipada que se lee de la sección "Fichaje" de appsettings.json.</summary>
public class FichajeOptions
{
    public const string Seccion = "Fichaje";

    /// <summary>Evita fichajes duplicados: minutos mínimos entre dos registros del mismo empleado.</summary>
    public int MinutosEntreFichajes { get; set; } = 1;
}
