using System.Text.Json.Serialization;

namespace SysGestionVentas.ApiClient.DTOs.Paginacion;

/// <summary>
/// Contrato de paginación devuelto por Spring Boot: PaginaRespuesta<T>.
/// page es base cero.
/// </summary>
public sealed class PaginaRespuesta<T>
{
    [JsonPropertyName("content")]
    public List<T> Content { get; set; } = [];

    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("size")]
    public int Size { get; set; }

    [JsonPropertyName("totalElements")]
    public long TotalElements { get; set; }

    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }

    [JsonPropertyName("first")]
    public bool First { get; set; }

    [JsonPropertyName("last")]
    public bool Last { get; set; }
}
