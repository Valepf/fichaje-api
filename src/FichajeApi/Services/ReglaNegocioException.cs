namespace FichajeApi.Services;

/// <summary>Se lanza cuando una operación viola una regla del negocio (ej. legajo duplicado).</summary>
public class ReglaNegocioException(string mensaje) : Exception(mensaje);
