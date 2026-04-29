namespace ECommerce.Application.DTOs.Usuarios;

/// <summary>
/// DTO para respuesta de datos de usuario
/// </summary>
public class UsuarioResponseDto
{
    /// <summary>
    /// ID del usuario
    /// </summary>
    public int IdUsuario { get; set; }

    /// <summary>
    /// Nombre de usuario
    /// </summary>
    public string NombreUsuario { get; set; }

    /// <summary>
    /// Correo del usuario
    /// </summary>
    public string Correo { get; set; }

    /// <summary>
    /// ID del rol asignado
    /// </summary>
    public int IdRol { get; set; }

    /// <summary>
    /// Nombre del rol
    /// </summary>
    public string NombreRol { get; set; }

    /// <summary>
    /// Indica si el usuario está activo
    /// </summary>
    public bool EsActivo { get; set; }

    /// <summary>
    /// Fecha de creación del usuario
    /// </summary>
    public DateTime FeCreacion { get; set; }
}
