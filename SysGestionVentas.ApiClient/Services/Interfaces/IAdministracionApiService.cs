using SysGestionVentas.ApiClient.DTOs.Administracion;
using SysGestionVentas.ApiClient.DTOs.Paginacion;

namespace SysGestionVentas.ApiClient.Services.Interfaces;

public interface IAdministracionApiService
{
    // USUARIOS
    Task<PaginaRespuesta<UsuarioDto>> Usuarios(
        int page = 0, int size = 20);

    Task<UsuarioDto?> Usuario(int id);

    Task<UsuarioDto?> CrearUsuario(UsuarioGuardarDto dto);

    Task<UsuarioDto?> ActualizarUsuario(
        int id, UsuarioActualizarDto dto);

    Task<UsuarioDto?> EstadoUsuario(int id, bool activo);

    Task<List<RolDto>> Roles();


    // PERMISOS
    Task<PaginaRespuesta<PermisoDto>> Permisos(
        int page = 0, int size = 50);

    Task<PaginaRespuesta<PermisoDto>> PermisosActivos(
        int page = 0, int size = 100);

    Task<PermisoDto?> Permiso(int id);

    Task<PermisoDto?> CrearPermiso(PermisoGuardarDto dto);

    Task<PermisoDto?> ActualizarPermiso(
        int id, PermisoGuardarDto dto);

    Task<PermisoDto?> EstadoPermiso(int id, bool activo);


    // ROLES Y PERMISOS
    Task<PaginaRespuesta<RolPermisoDto>> PermisosRol(
        int rolId, int page = 0, int size = 100);

    Task<RolPermisoDto?> AsignarPermiso(
        int rolId, int permisoId);

    Task<RolPermisoDto?> EstadoPermisoRol(
        int rolId, int permisoId, bool activo);


    // CLIENTES
    Task<PaginaRespuesta<ClienteDto>> Clientes(
        int page = 0, int size = 50);

    Task<ClienteDto?> CrearCliente(ClienteGuardarDto dto);

    Task<ClienteDto?> ActualizarCliente(
        ClienteModificarDto dto);

    Task DesactivarCliente(int id);


    // PROVEEDORES
    Task<PaginaRespuesta<ProveedorDto>> Proveedores(
        int page = 0, int size = 50);

    Task<ProveedorDto?> CrearProveedor(ProveedorGuardarDto dto);

    Task<ProveedorDto?> ActualizarProveedor(
        ProveedorModificarDto dto);

    Task DesactivarProveedor(int id);


    // DOCUMENTOS
    Task<List<TipoDocumentoDto>> TiposDocumento();

    Task<PaginaRespuesta<DocumentoDto>> Documentos(
        int page = 0, int size = 50);

    Task<DocumentoDto?> Documento(int id);

    Task<DocumentoDto?> CrearDocumento(DocumentoGuardarDto dto);

    Task<DocumentoDto?> AnularDocumento(int id);

    // DESCUENTOS

    Task<List<DescuentoDto>> Descuentos();

    Task<DescuentoDto?> CrearDescuento(
        DescuentoGuardarDto dto);

    Task<DescuentoDto?> ActualizarDescuento(
        int id,
        DescuentoGuardarDto dto);

    Task<DescuentoDto?> EstadoDescuento(
        int id,
        bool activo);

    Task<List<ProductoDescuentoDto>> DescuentosProducto(
        int idProducto);

    Task<List<ProductoDescuentoDto>> DescuentosVigentesProducto(
        int idProducto);

    Task<ProductoDescuentoDto?> AsignarDescuento(
        int idProducto,
        int idDescuento);

    Task<ProductoDescuentoDto?> EstadoAsignacionDescuento(
        int idProducto,
        int idDescuento,
        bool activo);
}