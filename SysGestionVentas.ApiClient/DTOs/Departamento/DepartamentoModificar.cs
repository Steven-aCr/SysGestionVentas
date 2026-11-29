using System.ComponentModel.DataAnnotations;

namespace SysGestionVentas.ApiClient.DTOs.Departamento;

public class DepartamentoModificar
{
    [Required(ErrorMessage = "El identificador es obligatorio.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "El identificador debe ser mayor a 0.")]
    public int IdDepartamento { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(255,
        ErrorMessage = "La descripción no puede exceder los 255 caracteres.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [Range(1, 2, ErrorMessage = "El estado debe ser 1 o 2.")]
    public int IdEstado { get; set; }
}