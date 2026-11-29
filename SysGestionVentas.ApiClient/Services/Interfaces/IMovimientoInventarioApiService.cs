using SysGestionVentas.ApiClient.DTOs.MovimientoInventario;
using SysGestionVentas.ApiClient.DTOs.Paginacion;

namespace SysGestionVentas.ApiClient.Services.Interfaces;

public interface IMovimientoInventarioApiService
{
    Task<List<MovimientoInventarioSalida>> ObtenerTodosAsync();
    Task<PaginaRespuesta<MovimientoInventarioSalida>> ObtenerPaginaAsync(int page = 0, int size = 10);
    Task<MovimientoInventarioSalida?> ObtenerPorIdAsync(int id);
    Task<List<MovimientoInventarioSalida>> ObtenerPorInventarioAsync(int idInventario);
    Task<PaginaRespuesta<MovimientoInventarioSalida>> ObtenerPorInventarioPaginaAsync(int idInventario, int page = 0, int size = 10);
    Task<MovimientoInventarioSalida?> GuardarAsync(MovimientoInventarioGuardar movimiento);
}
