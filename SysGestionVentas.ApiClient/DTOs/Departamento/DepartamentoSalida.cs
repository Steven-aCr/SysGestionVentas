namespace SysGestionVentas.ApiClient.DTOs.Departamento;

public class DepartamentoSalida
{
    public int IdDepartamento { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public int IdEstado { get; set; }
}