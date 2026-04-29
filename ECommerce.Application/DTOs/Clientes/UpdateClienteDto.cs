namespace ECommerce.Application.DTOs.Clientes;

/// <summary>
/// DTO para actualizar datos de cliente
/// </summary>
public class UpdateClienteDto
{
    /// <summary>
    /// Nombres del cliente
    /// </summary>
    public string Nombres { get; set; }

    /// <summary>
    /// Apellidos del cliente
    /// </summary>
    public string Apellidos { get; set; }

    /// <summary>
    /// Teléfono del cliente
    /// </summary>
    public string Telefono { get; set; }

    /// <summary>
    /// Dirección del cliente
    /// </summary>
    public string Direccion { get; set; }
}
