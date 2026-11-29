using System.Net;
using System.Net.Http.Json;
using SysGestionVentas.ApiClient.DTOs.MovimientoInventario;
using SysGestionVentas.ApiClient.DTOs.Paginacion;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Services.Implementaciones;

public class MovimientoInventarioApiService(HttpClient httpClient) : IMovimientoInventarioApiService
{
    private const string Endpoint = "api/movimientos-inventario";

    public async Task<PaginaRespuesta<MovimientoInventarioSalida>> ObtenerPaginaAsync(int page = 0, int size = 10)
        => await httpClient.GetFromJsonAsync<PaginaRespuesta<MovimientoInventarioSalida>>($"{Endpoint}?page={page}&size={size}")
           ?? new PaginaRespuesta<MovimientoInventarioSalida>();

    public Task<List<MovimientoInventarioSalida>> ObtenerTodosAsync()
        => ObtenerTodasLasPaginasAsync<MovimientoInventarioSalida>(Endpoint);

    public async Task<PaginaRespuesta<MovimientoInventarioSalida>> ObtenerPorInventarioPaginaAsync(int idInventario, int page = 0, int size = 10)
        => await httpClient.GetFromJsonAsync<PaginaRespuesta<MovimientoInventarioSalida>>($"{Endpoint}/inventario/{idInventario}?page={page}&size={size}")
           ?? new PaginaRespuesta<MovimientoInventarioSalida>();

    public Task<List<MovimientoInventarioSalida>> ObtenerPorInventarioAsync(int idInventario)
        => ObtenerTodasLasPaginasAsync<MovimientoInventarioSalida>($"{Endpoint}/inventario/{idInventario}");

    public async Task<MovimientoInventarioSalida?> ObtenerPorIdAsync(int id)
    {
        using var response = await httpClient.GetAsync($"{Endpoint}/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MovimientoInventarioSalida>();
    }

    public async Task<MovimientoInventarioSalida?> GuardarAsync(MovimientoInventarioGuardar movimiento)
    {
        using var response = await httpClient.PostAsJsonAsync(Endpoint, movimiento);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<MovimientoInventarioSalida>();
    }

    private async Task<List<T>> ObtenerTodasLasPaginasAsync<T>(string endpoint)
    {
        const int pageSize = 100;
        var resultados = new List<T>();
        var page = 0;

        while (true)
        {
            var respuesta = await httpClient.GetFromJsonAsync<PaginaRespuesta<T>>(
                $"{endpoint}?page={page}&size={pageSize}");

            if (respuesta is null || respuesta.Content.Count == 0)
                break;

            resultados.AddRange(respuesta.Content);

            if (respuesta.Last)
                break;

            page++;
        }

        return resultados;
    }
}
