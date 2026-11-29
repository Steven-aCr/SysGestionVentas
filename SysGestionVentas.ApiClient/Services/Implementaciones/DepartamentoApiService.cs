using System.Net;
using System.Net.Http.Json;
using SysGestionVentas.ApiClient.DTOs.Departamento;
using SysGestionVentas.ApiClient.DTOs.Paginacion;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Services.Implementaciones;

public class DepartamentoApiService(HttpClient httpClient)
    : IDepartamentoApiService
{
    private const string Endpoint = "api/departamentos";
    private const string EndpointActivos = "api/departamentos/activas";

    public async Task<PaginaRespuesta<DepartamentoSalida>> ObtenerPaginaAsync(
        int page = 0,
        int size = 10)
    {
        return await httpClient.GetFromJsonAsync<PaginaRespuesta<DepartamentoSalida>>(
            $"{Endpoint}?page={page}&size={size}")
            ?? new PaginaRespuesta<DepartamentoSalida>();
    }

    public Task<List<DepartamentoSalida>> ObtenerTodosAsync()
    {
        return ObtenerTodasLasPaginasAsync(Endpoint);
    }

    public Task<List<DepartamentoSalida>> ObtenerActivosAsync()
    {
        return ObtenerTodasLasPaginasAsync(EndpointActivos);
    }

    public async Task<DepartamentoSalida?> ObtenerPorIdAsync(int id)
    {
        using var response = await httpClient.GetAsync($"{Endpoint}/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<DepartamentoSalida>();
    }

    public async Task<DepartamentoSalida?> CrearAsync(
        DepartamentoGuardar dto)
    {
        using var response = await httpClient.PostAsJsonAsync(Endpoint, dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<DepartamentoSalida>();
    }

    public async Task<DepartamentoSalida?> ModificarAsync(
        DepartamentoModificar dto)
    {
        using var response = await httpClient.PutAsJsonAsync(Endpoint, dto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<DepartamentoSalida>();
    }

    public async Task<bool> DesactivarAsync(int id)
    {
        using var response = await httpClient.DeleteAsync($"{Endpoint}/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        response.EnsureSuccessStatusCode();

        return true;
    }

    private async Task<List<DepartamentoSalida>> ObtenerTodasLasPaginasAsync(
        string endpoint)
    {
        const int pageSize = 100;

        var resultados = new List<DepartamentoSalida>();
        var page = 0;

        while (true)
        {
            var respuesta =
                await httpClient.GetFromJsonAsync<PaginaRespuesta<DepartamentoSalida>>(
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