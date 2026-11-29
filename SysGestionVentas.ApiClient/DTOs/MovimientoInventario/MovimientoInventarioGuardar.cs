using System.ComponentModel.DataAnnotations;

namespace SysGestionVentas.ApiClient.DTOs.MovimientoInventario
{
    public class MovimientoInventarioGuardar
    {
        [Required]
        [Range(1, 4, ErrorMessage = "Seleccione un tipo de movimiento válido.")]
        public int IdTipoMovimiento { get; set; }

        // El backend permite cero para un ajuste que deja el stock final en cero.
        // Para entradas, salidas y devoluciones, el servicio del backend exige una cantidad mayor que cero.
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa.")]
        public int Cantidad { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "999999999999")]
        public decimal CostoUnitario { get; set; }

        public string? Notas { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdInventario { get; set; }

        public int? IdDetalleDocumento { get; set; }
    }
}
