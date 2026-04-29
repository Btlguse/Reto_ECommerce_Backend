namespace ECommerce.Application.DTOs.Clientes;

/// <summary>
/// DTO para crear un nuevo cliente
/// </summary>
public class CreateClienteDto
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
    /// Correo del cliente
    /// </summary>
    public string Correo { get; set; }

    /// <summary>
    /// Teléfono del cliente
    /// </summary>
    public string Telefono { get; set; }

    /// <summary>
    /// Dirección del cliente
    /// </summary>
    public string Direccion { get; set; }

    /// <summary>
    /// Número de identificación
    /// </summary>
    public string Identificacion { get; set; }
}
