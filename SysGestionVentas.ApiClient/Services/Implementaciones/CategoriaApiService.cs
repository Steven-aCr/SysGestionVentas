
using System.Net;
using System.Net.Http.Json;
using SysGestionVentas.ApiClient.DTOs.Categoria;
using SysGestionVentas.ApiClient.DTOs.Paginacion;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Services.Implementaciones;

public class CategoriaApiService(HttpClient httpClient) : ICategoriaApiService
{
    private const string Endpoint = "api/categorias";
    private const string EndpointActivas = "api/categorias/activas";

    public async Task<PaginaRespuesta<CategoriaSalida>> ObtenerPaginaAsync(
        int page = 0,
        int size = 10)
    {
        return await httpClient.GetFromJsonAsync<PaginaRespuesta<CategoriaSalida>>(
            $"{Endpoint}?page={page}&size={size}")
            ?? new PaginaRespuesta<CategoriaSalida>();
    }

    public Task<List<CategoriaSalida>> ObtenerTodosAsync()
    {
        return ObtenerTodasLasPaginasAsync(Endpoint);
    }

    public async Task<PaginaRespuesta<CategoriaSalida>> ObtenerActivasPaginaAsync(
        int page = 0,
        int size = 10)
    {
        return await httpClient.GetFromJsonAsync<PaginaRespuesta<CategoriaSalida>>(
            $"{EndpointActivas}?page={page}&size={size}")
            ?? new PaginaRespuesta<CategoriaSalida>();
    }

    public Task<List<CategoriaSalida>> ObtenerActivasAsync()
    {
        return ObtenerTodasLasPaginasAsync(EndpointActivas);
    }

    public async Task<CategoriaSalida?> ObtenerPorIdAsync(int id)
    {
        using var response = await httpClient.GetAsync($"{Endpoint}/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CategoriaSalida>();
    }

    public async Task<CategoriaSalida?> CrearAsync(CategoriaGuardar dto)
    {
        using var response = await httpClient.PostAsJsonAsync(Endpoint, dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CategoriaSalida>();
    }

    public async Task<CategoriaSalida?> ModificarAsync(CategoriaModificar dto)
    {
        using var response = await httpClient.PutAsJsonAsync(Endpoint, dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CategoriaSalida>();
    }

    public async Task<bool> EliminarAsync(int id)
    {
        using var response = await httpClient.DeleteAsync($"{Endpoint}/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        response.EnsureSuccessStatusCode();

        return true;
    }

    private async Task<List<CategoriaSalida>> ObtenerTodasLasPaginasAsync(
        string endpoint)
    {
        const int pageSize = 100;

        var resultados = new List<CategoriaSalida>();
        var page = 0;

        while (true)
        {
            var respuesta =
                await httpClient.GetFromJsonAsync<PaginaRespuesta<CategoriaSalida>>(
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
