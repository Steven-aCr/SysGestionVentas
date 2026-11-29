
namespace SysGestionVentas.ApiClient.DTOs.Empleados;

public sealed class EmpleadoDto
{
    public int IdEmpleado { get; set; }

    public string CodigoEmpleado { get; set; } = "";

    public DateTime FechaContratacion { get; set; }

    public decimal Salario { get; set; }

    public int? IdDepartamento { get; set; }

    public string? NombreDepartamento { get; set; }

    public int? IdUsuario { get; set; }

    public string? NombreUsuario { get; set; }

    public int IdPersona { get; set; }

    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string Telefono { get; set; } = "";

    public string? Dui { get; set; }

    public int IdEstado { get; set; }

    public bool Activo => IdEstado == 1;
}
