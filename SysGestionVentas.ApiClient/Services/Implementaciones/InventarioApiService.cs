using System.Net;
using System.Net.Http.Json;
using SysGestionVentas.ApiClient.DTOs.Inventario;
using SysGestionVentas.ApiClient.DTOs.Paginacion;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Services.Implementaciones;

public class InventarioApiService(HttpClient httpClient) : IInventarioApiService
{
    private const string Endpoint = "api/inventario";

    public async Task<PaginaRespuesta<InventarioSalida>> ObtenerPaginaAsync(int page = 0, int size = 10)
        => await httpClient.GetFromJsonAsync<PaginaRespuesta<InventarioSalida>>($"{Endpoint}?page={page}&size={size}")
           ?? new PaginaRespuesta<InventarioSalida>();

    public Task<List<InventarioSalida>> ObtenerTodosAsync()
        => ObtenerTodasLasPaginasAsync<InventarioSalida>(Endpoint);

    public async Task<InventarioSalida?> ObtenerPorProductoAsync(int idProducto)
    {
        using var response = await httpClient.GetAsync($"{Endpoint}/producto/{idProducto}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InventarioSalida>();
    }

    public async Task<InventarioSalida?> CrearAsync(InventarioGuardar dto)
    {
        using var response = await httpClient.PostAsJsonAsync(Endpoint, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InventarioSalida>();
    }

    public async Task<InventarioSalida?> ModificarAsync(InventarioModificar dto)
    {
        using var response = await httpClient.PutAsJsonAsync(Endpoint, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<InventarioSalida>();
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
