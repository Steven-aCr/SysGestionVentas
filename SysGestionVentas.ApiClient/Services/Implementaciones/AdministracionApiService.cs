using System.Net;
using System.Net.Http.Json;
using SysGestionVentas.ApiClient.DTOs.Administracion;
using SysGestionVentas.ApiClient.DTOs.Paginacion;
using SysGestionVentas.ApiClient.Services.Interfaces;

namespace SysGestionVentas.ApiClient.Services.Implementaciones;

public sealed class AdministracionApiService(HttpClient http)
    : IAdministracionApiService
{
    // =========================================================
    // MÉTODOS AUXILIARES
    // =========================================================

    private async Task<T> Page<T>(string url)
    {
        return await http.GetFromJsonAsync<T>(url)
            ?? throw new InvalidOperationException(
                "La API devolvió una respuesta vacía.");
    }

    private async Task<T?> Get<T>(string url)
    {
        using var response = await http.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return default;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>();
    }

    private async Task<T?> Send<T>(
        HttpMethod method,
        string url,
        object? body = null)
    {
        using var request = new HttpRequestMessage(method, url);

        if (body != null)
            request.Content = JsonContent.Create(body);

        using var response = await http.SendAsync(request);

        response.EnsureSuccessStatusCode();

        if (response.StatusCode == HttpStatusCode.NoContent)
            return default;

        return await response.Content.ReadFromJsonAsync<T>();
    }


    // =========================================================
    // USUARIOS
    // =========================================================

    public Task<PaginaRespuesta<UsuarioDto>> Usuarios(
        int page = 0, int size = 20)
    {
        return Page<PaginaRespuesta<UsuarioDto>>(
            $"api/usuarios?page={page}&size={size}");
    }

    public Task<UsuarioDto?> Usuario(int id)
    {
        return Get<UsuarioDto>($"api/usuarios/{id}");
    }

    public Task<UsuarioDto?> CrearUsuario(UsuarioGuardarDto dto)
    {
        return Send<UsuarioDto>(
            HttpMethod.Post,
            "api/usuarios",
            dto);
    }

    public Task<UsuarioDto?> ActualizarUsuario(
        int id, UsuarioActualizarDto dto)
    {
        return Send<UsuarioDto>(
            HttpMethod.Put,
            $"api/usuarios/{id}",
            dto);
    }

    public Task<UsuarioDto?> EstadoUsuario(int id, bool activo)
    {
        return Send<UsuarioDto>(
            HttpMethod.Patch,
            $"api/usuarios/{id}/estado",
            new { activo });
    }

    public async Task<List<RolDto>> Roles()
    {
        return await http.GetFromJsonAsync<List<RolDto>>(
            "api/usuarios/roles") ?? [];
    }


    // =========================================================
    // PERMISOS
    // =========================================================

    public Task<PaginaRespuesta<PermisoDto>> Permisos(
        int page = 0, int size = 50)
    {
        return Page<PaginaRespuesta<PermisoDto>>(
            $"api/permisos?page={page}&size={size}");
    }

    public Task<PaginaRespuesta<PermisoDto>> PermisosActivos(
        int page = 0, int size = 100)
    {
        return Page<PaginaRespuesta<PermisoDto>>(
            $"api/permisos/activos?page={page}&size={size}");
    }

    public Task<PermisoDto?> Permiso(int id)
    {
        return Get<PermisoDto>($"api/permisos/{id}");
    }

    public Task<PermisoDto?> CrearPermiso(PermisoGuardarDto dto)
    {
        return Send<PermisoDto>(
            HttpMethod.Post,
            "api/permisos",
            dto);
    }

    public Task<PermisoDto?> ActualizarPermiso(
        int id, PermisoGuardarDto dto)
    {
        return Send<PermisoDto>(
            HttpMethod.Put,
            $"api/permisos/{id}",
            dto);
    }

    public Task<PermisoDto?> EstadoPermiso(int id, bool activo)
    {
        return Send<PermisoDto>(
            HttpMethod.Patch,
            $"api/permisos/{id}/estado",
            new { activo });
    }


    // =========================================================
    // ROLES Y PERMISOS
    // =========================================================

    public Task<PaginaRespuesta<RolPermisoDto>> PermisosRol(
        int rolId, int page = 0, int size = 100)
    {
        return Page<PaginaRespuesta<RolPermisoDto>>(
            $"api/roles/{rolId}/permisos?page={page}&size={size}");
    }

    public Task<RolPermisoDto?> AsignarPermiso(
        int rolId, int permisoId)
    {
        return Send<RolPermisoDto>(
            HttpMethod.Post,
            $"api/roles/{rolId}/permisos",
            new { permisoId });
    }

    public Task<RolPermisoDto?> EstadoPermisoRol(
        int rolId, int permisoId, bool activo)
    {
        return Send<RolPermisoDto>(
            HttpMethod.Patch,
            $"api/roles/{rolId}/permisos/{permisoId}/estado",
            new { activo });
    }


    // =========================================================
    // CLIENTES
    // =========================================================

    public Task<PaginaRespuesta<ClienteDto>> Clientes(
        int page = 0, int size = 50)
    {
        return Page<PaginaRespuesta<ClienteDto>>(
            $"api/clientes?page={page}&size={size}");
    }

    public Task<ClienteDto?> CrearCliente(ClienteGuardarDto dto)
    {
        return Send<ClienteDto>(
            HttpMethod.Post,
            "api/clientes",
            dto);
    }

    public Task<ClienteDto?> ActualizarCliente(
        ClienteModificarDto dto)
    {
        return Send<ClienteDto>(
            HttpMethod.Put,
            "api/clientes",
            dto);
    }

    public async Task DesactivarCliente(int id)
    {
        await Send<object>(
            HttpMethod.Delete,
            $"api/clientes/{id}");
    }


    // =========================================================
    // PROVEEDORES
    // =========================================================

    public Task<PaginaRespuesta<ProveedorDto>> Proveedores(
        int page = 0, int size = 50)
    {
        return Page<PaginaRespuesta<ProveedorDto>>(
            $"api/proveedores?page={page}&size={size}");
    }

    public Task<ProveedorDto?> CrearProveedor(
        ProveedorGuardarDto dto)
    {
        return Send<ProveedorDto>(
            HttpMethod.Post,
            "api/proveedores",
            dto);
    }

    public Task<ProveedorDto?> ActualizarProveedor(
        ProveedorModificarDto dto)
    {
        return Send<ProveedorDto>(
            HttpMethod.Put,
            "api/proveedores",
            dto);
    }

    public async Task DesactivarProveedor(int id)
    {
        await Send<object>(
            HttpMethod.Delete,
            $"api/proveedores/{id}");
    }


    // =========================================================
    // DOCUMENTOS
    // =========================================================

    public async Task<List<TipoDocumentoDto>> TiposDocumento()
    {
        return await http.GetFromJsonAsync<List<TipoDocumentoDto>>(
            "api/documentos/tipos") ?? [];
    }

    public Task<PaginaRespuesta<DocumentoDto>> Documentos(
        int page = 0, int size = 50)
    {
        return Page<PaginaRespuesta<DocumentoDto>>(
            $"api/documentos?page={page}&size={size}");
    }

    public Task<DocumentoDto?> Documento(int id)
    {
        return Get<DocumentoDto>($"api/documentos/{id}");
    }

    public Task<DocumentoDto?> CrearDocumento(
        DocumentoGuardarDto dto)
    {
        return Send<DocumentoDto>(
            HttpMethod.Post,
            "api/documentos",
            dto);
    }

    public Task<DocumentoDto?> AnularDocumento(int id)
    {
        return Send<DocumentoDto>(
            HttpMethod.Patch,
            $"api/documentos/{id}/anular");
    }

    // =========================================================
    // DESCUENTOS
    // =========================================================

    public async Task<List<DescuentoDto>> Descuentos()
    {
        return await http.GetFromJsonAsync<List<DescuentoDto>>(
            "api/descuentos") ?? [];
    }

    public Task<DescuentoDto?> CrearDescuento(
        DescuentoGuardarDto dto)
    {
        return Send<DescuentoDto>(
            HttpMethod.Post,
            "api/descuentos",
            dto);
    }

    public Task<DescuentoDto?> ActualizarDescuento(
        int id,
        DescuentoGuardarDto dto)
    {
        return Send<DescuentoDto>(
            HttpMethod.Put,
            $"api/descuentos/{id}",
            dto);
    }

    public Task<DescuentoDto?> EstadoDescuento(
        int id,
        bool activo)
    {
        return Send<DescuentoDto>(
            HttpMethod.Patch,
            $"api/descuentos/{id}/estado",
            new { activo });
    }

    public async Task<List<ProductoDescuentoDto>> DescuentosProducto(
        int idProducto)
    {
        return await http.GetFromJsonAsync<List<ProductoDescuentoDto>>(
            $"api/descuentos/producto/{idProducto}") ?? [];
    }

    public async Task<List<ProductoDescuentoDto>> DescuentosVigentesProducto(
        int idProducto)
    {
        return await http.GetFromJsonAsync<List<ProductoDescuentoDto>>(
            $"api/descuentos/producto/{idProducto}/vigentes") ?? [];
    }

    public Task<ProductoDescuentoDto?> AsignarDescuento(
        int idProducto,
        int idDescuento)
    {
        return Send<ProductoDescuentoDto>(
            HttpMethod.Post,
            $"api/descuentos/producto/{idProducto}",
            new ProductoDescuentoGuardarDto
            {
                IdDescuento = idDescuento
            });
    }

    public Task<ProductoDescuentoDto?> EstadoAsignacionDescuento(
        int idProducto,
        int idDescuento,
        bool activo)
    {
        return Send<ProductoDescuentoDto>(
            HttpMethod.Patch,
            $"api/descuentos/producto/{idProducto}/{idDescuento}/estado",
            new { activo });
    }
}