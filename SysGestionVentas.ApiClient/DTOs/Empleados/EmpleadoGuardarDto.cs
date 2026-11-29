
using System.ComponentModel.DataAnnotations;

namespace SysGestionVentas.ApiClient.DTOs.Empleados;

public class EmpleadoGuardarDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, MinimumLength = 2)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(50, MinimumLength = 2)]
    public string Apellido { get; set; } = "";

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(255)]
    public string Direccion { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(
        @"^\d{4}-\d{4}$",
        ErrorMessage = "Formato de teléfono: 1234-5678."
    )]
    public string Telefono { get; set; } = "";

    [RegularExpression(
        @"^$|^\d{8}-\d$",
        ErrorMessage = "Formato de DUI: 12345678-9."
    )]
    public string? Dui { get; set; }

    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(50, MinimumLength = 3)]
    public string CodigoEmpleado { get; set; } = "";

    [Required(ErrorMessage = "La fecha de contratación es obligatoria.")]
    public DateTime FechaContratacion { get; set; } = DateTime.Today;

    [Range(0.01, 99999999.99,
        ErrorMessage = "El salario debe ser mayor a cero.")]
    public decimal Salario { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "El departamento no es válido.")]
    public int? IdDepartamento { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "El usuario no es válido.")]
    public int? IdUsuario { get; set; }
}
