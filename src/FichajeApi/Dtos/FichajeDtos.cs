using System.ComponentModel.DataAnnotations;
using FichajeApi.Models;

namespace FichajeApi.Dtos;

public record FichajeDto(int Id, int EmpleadoId, TipoFichaje Tipo, DateTime FechaHora);

public record RegistrarFichajeDto
{
    /// <summary>"Entrada" o "Salida". Es nullable para que [Required] detecte si falta.</summary>
    [Required]
    public TipoFichaje? Tipo { get; init; }
}
