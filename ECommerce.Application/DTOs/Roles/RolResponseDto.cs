namespace ECommerce.Application.DTOs.Roles;

/// <summary>
/// DTO para respuesta de datos de rol
/// </summary>
public class RolResponseDto
{
    /// <summary>
    /// ID del rol
    /// </summary>
    public int IdRol { get; set; }

    /// <summary>
    /// Nombre del rol
    /// </summary>
    public string Nombre { get; set; }

    /// <summary>
    /// Descripción del rol
    /// </summary>
    public string Descripcion { get; set; }
}
