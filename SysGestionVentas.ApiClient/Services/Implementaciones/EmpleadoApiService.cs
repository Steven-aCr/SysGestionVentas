
using System.Net;
using System.Net.Http.Json;
using SysGestionVentas.ApiClient.DTOs.Empleados;
using SysGestionVentas.ApiClient.DTOs.Paginacion;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Services.Implementaciones;

public sealed class EmpleadoApiService(HttpClient http)
    : IEmpleadoApiService
{
    public async Task<PaginaRespuesta<EmpleadoDto>> ObtenerTodosAsync(
        int page = 0,
        int size = 10,
        string? busqueda = null,
        int? estado = null,
        int? departamentoId = null)
    {
        var parametros = new List<string>
        {
            $"page={page}",
            $"size={size}"
        };

        if (!string.IsNullOrWhiteSpace(busqueda))
            parametros.Add(
                $"busqueda={Uri.EscapeDataString(busqueda.Trim())}");

        if (estado.HasValue)
            parametros.Add($"estado={estado.Value}");

        if (departamentoId.HasValue)
            parametros.Add($"departamentoId={departamentoId.Value}");

        var url = "api/empleados?" + string.Join("&", parametros);

        return await http.GetFromJsonAsync<PaginaRespuesta<EmpleadoDto>>(url)
            ?? throw new InvalidOperationException(
                "La API devolvió una respuesta vacía.");
    }

    public async Task<EmpleadoDto?> ObtenerPorIdAsync(int id)
    {
        using var response = await http.GetAsync($"api/empleados/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        await AsegurarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<EmpleadoDto>();
    }

    public async Task<EmpleadoDto?> CrearAsync(EmpleadoGuardarDto dto)
    {
        using var response = await http.PostAsJsonAsync(
            "api/empleados",
            dto
        );

        await AsegurarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<EmpleadoDto>();
    }

    public async Task<EmpleadoDto?> ModificarAsync(
        int id,
        EmpleadoModificarDto dto)
    {
        using var response = await http.PutAsJsonAsync(
            $"api/empleados/{id}",
            dto
        );

        await AsegurarRespuesta(response);

        return await response.Content.ReadFromJsonAsync<EmpleadoDto>();
    }

    public async Task CambiarEstadoAsync(int id, bool activo)
    {
        using var response = await http.PatchAsJsonAsync(
            $"api/empleados/{id}/estado",
            new { activo }
        );

        await AsegurarRespuesta(response);
    }

    private static async Task AsegurarRespuesta(
        HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var contenido = await response.Content.ReadAsStringAsync();

        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(contenido)
                ? $"Error HTTP {(int)response.StatusCode}: {response.ReasonPhrase}"
                : contenido,
            null,
            response.StatusCode
        );
    }
}
