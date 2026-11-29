
using SysGestionVentas.ApiClient.DTOs.Categoria;
using SysGestionVentas.ApiClient.DTOs.Paginacion;

namespace SysGestionVentas.ApiClient.Services.Interfaces;

public interface ICategoriaApiService
{
    Task<List<CategoriaSalida>> ObtenerTodosAsync();

    Task<PaginaRespuesta<CategoriaSalida>> ObtenerPaginaAsync(
        int page = 0,
        int size = 10);

    Task<List<CategoriaSalida>> ObtenerActivasAsync();

    Task<PaginaRespuesta<CategoriaSalida>> ObtenerActivasPaginaAsync(
        int page = 0,
        int size = 10);

    Task<CategoriaSalida?> ObtenerPorIdAsync(int id);

    Task<CategoriaSalida?> CrearAsync(CategoriaGuardar dto);

    Task<CategoriaSalida?> ModificarAsync(CategoriaModificar dto);

    Task<bool> EliminarAsync(int id);
}
