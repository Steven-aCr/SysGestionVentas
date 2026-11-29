
using SysGestionVentas.ApiClient.DTOs.Empleados;
using SysGestionVentas.ApiClient.DTOs.Paginacion;

namespace SysGestionVentas.ApiClient.Services.Interfaces;

public interface IEmpleadoApiService
{
    Task<PaginaRespuesta<EmpleadoDto>> ObtenerTodosAsync(
        int page = 0,
        int size = 10,
        string? busqueda = null,
        int? estado = null,
        int? departamentoId = null
    );

    Task<EmpleadoDto?> ObtenerPorIdAsync(int id);

    Task<EmpleadoDto?> CrearAsync(EmpleadoGuardarDto dto);

    Task<EmpleadoDto?> ModificarAsync(
        int id,
        EmpleadoModificarDto dto
    );

    Task CambiarEstadoAsync(int id, bool activo);
}
