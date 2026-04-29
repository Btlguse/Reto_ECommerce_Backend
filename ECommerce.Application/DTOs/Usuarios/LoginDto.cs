namespace ECommerce.Application.DTOs.Usuarios;

/// <summary>
/// DTO para login de usuarios
/// </summary>
public class LoginDto
{
    /// <summary>
    /// Nombre de usuario o correo
    /// </summary>
    public string NombreUsuario { get; set; }

    /// <summary>
    /// Contraseña sin encriptar (será hasheada en el servidor)
    /// </summary>
    public string Clave { get; set; }
}
