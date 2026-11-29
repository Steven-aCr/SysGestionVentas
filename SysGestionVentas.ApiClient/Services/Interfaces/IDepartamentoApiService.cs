using SysGestionVentas.ApiClient.DTOs.Departamento;
using SysGestionVentas.ApiClient.DTOs.Paginacion;

namespace SysGestionVentas.ApiClient.Services.Interfaces;

public interface IDepartamentoApiService
{
    Task<List<DepartamentoSalida>> ObtenerTodosAsync();

    Task<PaginaRespuesta<DepartamentoSalida>> ObtenerPaginaAsync(
        int page = 0,
        int size = 10);

    Task<List<DepartamentoSalida>> ObtenerActivosAsync();

    Task<DepartamentoSalida?> ObtenerPorIdAsync(int id);

    Task<DepartamentoSalida?> CrearAsync(DepartamentoGuardar dto);

    Task<DepartamentoSalida?> ModificarAsync(DepartamentoModificar dto);

    Task<bool> DesactivarAsync(int id);
}