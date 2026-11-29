using SysGestionVentas.ApiClient.DTOs.Inventario;
using SysGestionVentas.ApiClient.DTOs.Paginacion;

namespace SysGestionVentas.ApiClient.Services.Interfaces;

public interface IInventarioApiService
{
    Task<List<InventarioSalida>> ObtenerTodosAsync();
    Task<PaginaRespuesta<InventarioSalida>> ObtenerPaginaAsync(int page = 0, int size = 10);
    Task<InventarioSalida?> ObtenerPorProductoAsync(int idProducto);
    Task<InventarioSalida?> CrearAsync(InventarioGuardar dto);
    Task<InventarioSalida?> ModificarAsync(InventarioModificar dto);
}
