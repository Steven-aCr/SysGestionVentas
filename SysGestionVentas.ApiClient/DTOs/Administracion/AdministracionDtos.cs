namespace SysGestionVentas.ApiClient.DTOs.Administracion;


// =============================================================
// USUARIOS
// =============================================================

public sealed class UsuarioDto
{
    public int UsuarioId { get; set; }

    public string Username { get; set; } = "";

    public string Email { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string Telefono { get; set; } = "";

    public string? Dui { get; set; }

    public int RolId { get; set; }

    public string NombreRol { get; set; } = "";

    public bool Activo { get; set; }

    public string? NombreEstado { get; set; }

    public string? CodigoEmpleado { get; set; }

    public DateTime? FechaContratacion { get; set; }

    public decimal? Salario { get; set; }

    public int? IdDepartamento { get; set; }
}


public sealed class UsuarioGuardarDto
{
    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string? Dui { get; set; }

    public string Telefono { get; set; } = "";

    public string Username { get; set; } = "";

    public string Email { get; set; } = "";

    // La API exige una contraseña entre 8 y 255 caracteres.
    public string Password { get; set; } = "";

    public int RolId { get; set; }

    public string? CodigoEmpleado { get; set; }

    public DateTime? FechaContratacion { get; set; }

    public decimal? Salario { get; set; }

    public int? IdDepartamento { get; set; }
}


public sealed class UsuarioActualizarDto
{
    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string? Dui { get; set; }

    public string Telefono { get; set; } = "";

    public string Username { get; set; } = "";

    public string Email { get; set; } = "";

    public int RolId { get; set; }

    public string? CodigoEmpleado { get; set; }

    public DateTime? FechaContratacion { get; set; }

    public decimal? Salario { get; set; }

    public int? IdDepartamento { get; set; }
}


// =============================================================
// ROLES
// =============================================================

public sealed class RolDto
{
    public int RolId { get; set; }

    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }
}


// =============================================================
// PERMISOS
// =============================================================

public sealed class PermisoDto
{
    public int PermisoId { get; set; }

    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }
}


public sealed class PermisoGuardarDto
{
    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }
}


// =============================================================
// RELACIÓN ROLES Y PERMISOS
// =============================================================

public sealed class RolPermisoDto
{
    public int RolId { get; set; }

    public string NombreRol { get; set; } = "";

    public int PermisoId { get; set; }

    public string NombrePermiso { get; set; } = "";

    public string? DescripcionPermiso { get; set; }

    public bool Activo { get; set; }

    public bool PermisoActivo { get; set; }

    public bool AccesoEfectivo { get; set; }
}


// =============================================================
// CLIENTES
// =============================================================

public sealed class ClienteDto
{
    public int IdCliente { get; set; }

    public int IdPersona { get; set; }

    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string Telefono { get; set; } = "";

    public string? Dui { get; set; }

    public int IdEstado { get; set; }
}


public class ClienteGuardarDto
{
    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string Telefono { get; set; } = "";

    public string? Dui { get; set; }
}


public sealed class ClienteModificarDto : ClienteGuardarDto
{
    public int IdCliente { get; set; }

    public int IdEstado { get; set; }
}


// =============================================================
// PROVEEDORES
// =============================================================

public sealed class ProveedorDto
{
    public int IdProveedor { get; set; }

    public int IdPersona { get; set; }

    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string Telefono { get; set; } = "";

    public string? Dui { get; set; }

    public string NombreEmpresa { get; set; } = "";

    public string Nit { get; set; } = "";

    public string Nrc { get; set; } = "";

    public string? Descripcion { get; set; }

    public int IdEstado { get; set; }
}


public class ProveedorGuardarDto
{
    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Direccion { get; set; } = "";

    public string Telefono { get; set; } = "";

    public string? Dui { get; set; }

    public string NombreEmpresa { get; set; } = "";

    public string Nit { get; set; } = "";

    public string Nrc { get; set; } = "";

    public string? Descripcion { get; set; }
}


public sealed class ProveedorModificarDto : ProveedorGuardarDto
{
    public int IdProveedor { get; set; }

    public int IdEstado { get; set; }
}


// =============================================================
// DOCUMENTOS
// =============================================================

public sealed class TipoDocumentoDto
{
    public int IdTipoDocumento { get; set; }

    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }

    public int IdEstado { get; set; }

    public int? IdTipoMovimientoPredeterminado { get; set; }
}


public sealed class DocumentoDetalleGuardarDto
{
    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public int? IdDescuentoSeleccionado { get; set; }

    public decimal PorcentajeImpuesto { get; set; }

    public string? Notas { get; set; }
}


public sealed class DocumentoGuardarDto
{
    public int IdTipoDocumento { get; set; }

    public string NumeroDocumento { get; set; } = "";

    public int IdPersona { get; set; }

    public List<DocumentoDetalleGuardarDto> Detalles { get; set; } = [];
}


public sealed class DocumentoDetalleDto
{
    public int IdDetalleDocumento { get; set; }

    public int IdProducto { get; set; }

    public int? IdDescuento { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal MontoDescuento { get; set; }

    public decimal PorcentajeDescuento { get; set; }

    public decimal Subtotal { get; set; }

    public decimal PorcentajeImpuesto { get; set; }

    public decimal MontoImpuesto { get; set; }

    public decimal MontoTotal { get; set; }

    public string? Notas { get; set; }
}

public sealed class DocumentoDto
{
    public int IdDocumento { get; set; }

    public int IdTipoDocumento { get; set; }

    public string NumeroDocumento { get; set; } = "";

    public DateTime FechaEmision { get; set; }

    public decimal MontoTotal { get; set; }

    public int IdPersona { get; set; }

    public int CreadoPorUsuario { get; set; }

    public int IdEstado { get; set; }

    public List<DocumentoDetalleDto> Detalles { get; set; } = [];
}

public sealed class DescuentoDto
{
    public int IdDescuento { get; set; }

    public string Nombre { get; set; } = "";

    public decimal Porcentaje { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public DateTime FechaCreacion { get; set; }

    public int IdEstado { get; set; }
}

public sealed class DescuentoGuardarDto
{
    public string Nombre { get; set; } = "";

    public decimal Porcentaje { get; set; }

    public DateTime FechaInicio { get; set; } = DateTime.Now;

    public DateTime FechaFin { get; set; } = DateTime.Now.AddDays(7);
}

public sealed class ProductoDescuentoDto
{
    public int IdProducto { get; set; }

    public int IdDescuento { get; set; }

    public string Nombre { get; set; } = "";

    public decimal Porcentaje { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public int IdEstadoDescuento { get; set; }

    public bool ActivoAsignacion { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public int AsignadoPorUsuario { get; set; }

    public bool Vigente { get; set; }
}

public sealed class ProductoDescuentoGuardarDto
{
    public int IdDescuento { get; set; }
}