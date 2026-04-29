namespace ECommerce.Application.DTOs.Usuarios;

/// <summary>
/// DTO para registro de nuevos usuarios
/// </summary>
public class RegisterDto
{
    /// <summary>
    /// Nombre de usuario único
    /// </summary>
    public string NombreUsuario { get; set; }

    /// <summary>
    /// Correo electrónico único
    /// </summary>
    public string Correo { get; set; }

    /// <summary>
    /// Contraseña sin encriptar
    /// </summary>
    public string Clave { get; set; }

    /// <summary>
    /// Confirmación de la contraseña
    /// </summary>
    public string ConfirmarClave { get; set; }

    /// <summary>
    /// ID del rol (por defecto 2 para Cliente)
    /// </summary>
    public int? IdRol { get; set; } = 2; // Cliente por defecto
}
