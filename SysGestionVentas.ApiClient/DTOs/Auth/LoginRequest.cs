using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SysGestionVentas.ApiClient.DTOs.Auth;

public sealed class LoginRequest
{
    [Required]
    [JsonPropertyName("identificador")]
    public string Identificador { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}