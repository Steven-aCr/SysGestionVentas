using SysGestionVentas.ApiClient.DTOs.Producto;
using SysGestionVentas.ApiClient.DTOs.Paginacion;

namespace SysGestionVentas.ApiClient.Services.Interfaces;

public interface IProductoApiService
{
    Task<List<ProductoSalida>> ObtenerTodosAsync();
    Task<PaginaRespuesta<ProductoSalida>> ObtenerPaginaAsync(int page = 0, int size = 10);
    Task<ProductoSalida?> ObtenerPorIdAsync(int id);
    Task<List<ProductoSalida>> ObtenerPorCategoriaAsync(int idCategoria);
    Task<PaginaRespuesta<ProductoSalida>> ObtenerPorCategoriaPaginaAsync(int idCategoria, int page = 0, int size = 10);
    Task<ProductoSalida?> CrearAsync(ProductoGuardar dto);
    Task<ProductoSalida?> ModificarAsync(ProductoModificar dto);
}
