using System.Net;
using System.Net.Http.Json;
using SysGestionVentas.ApiClient.DTOs.Producto;
using SysGestionVentas.ApiClient.DTOs.Paginacion;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Services.Implementaciones;

public class ProductoApiService(HttpClient httpClient) : IProductoApiService
{
    private const string Endpoint = "api/productos";

    public async Task<PaginaRespuesta<ProductoSalida>> ObtenerPaginaAsync(int page = 0, int size = 10)
        => await httpClient.GetFromJsonAsync<PaginaRespuesta<ProductoSalida>>($"{Endpoint}?page={page}&size={size}")
           ?? new PaginaRespuesta<ProductoSalida>();

    public Task<List<ProductoSalida>> ObtenerTodosAsync()
        => ObtenerTodasLasPaginasAsync<ProductoSalida>(Endpoint);

    public async Task<PaginaRespuesta<ProductoSalida>> ObtenerPorCategoriaPaginaAsync(int idCategoria, int page = 0, int size = 10)
        => await httpClient.GetFromJsonAsync<PaginaRespuesta<ProductoSalida>>($"{Endpoint}/categoria/{idCategoria}?page={page}&size={size}")
           ?? new PaginaRespuesta<ProductoSalida>();

    public Task<List<ProductoSalida>> ObtenerPorCategoriaAsync(int idCategoria)
        => ObtenerTodasLasPaginasAsync<ProductoSalida>($"{Endpoint}/categoria/{idCategoria}");

    public async Task<ProductoSalida?> ObtenerPorIdAsync(int id)
    {
        using var response = await httpClient.GetAsync($"{Endpoint}/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductoSalida>();
    }

    public async Task<ProductoSalida?> CrearAsync(ProductoGuardar dto)
    {
        using var response = await httpClient.PostAsJsonAsync(Endpoint, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductoSalida>();
    }

    public async Task<ProductoSalida?> ModificarAsync(ProductoModificar dto)
    {
        using var response = await httpClient.PutAsJsonAsync(Endpoint, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductoSalida>();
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
