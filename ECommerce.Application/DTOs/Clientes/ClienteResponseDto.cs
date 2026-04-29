namespace ECommerce.Application.DTOs.Clientes;

/// <summary>
/// DTO para respuesta de datos de cliente
/// </summary>
public class ClienteResponseDto
{
    /// <summary>
    /// ID del cliente
    /// </summary>
    public int IdCliente { get; set; }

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
    /// Número de identificación del cliente
    /// </summary>
    public string Identificacion { get; set; }

    /// <summary>
    /// Indica si el cliente está activo
    /// </summary>
    public bool EsActivo { get; set; }

    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime FeCreacion { get; set; }
}
