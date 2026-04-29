namespace ECommerce.Application.DTOs.Usuarios;

/// <summary>
/// DTO para respuesta de login con token JWT
/// </summary>
public class LoginResponseDto
{
    /// <summary>
    /// Token JWT para autenticación
    /// </summary>
    public string Token { get; set; }

    /// <summary>
    /// Datos del usuario autenticado
    /// </summary>
    public UsuarioResponseDto Usuario { get; set; }

    /// <summary>
    /// Tipo de token (siempre "Bearer")
    /// </summary>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Tiempo de expiración del token en minutos
    /// </summary>
    public int ExpiresIn { get; set; }
}
