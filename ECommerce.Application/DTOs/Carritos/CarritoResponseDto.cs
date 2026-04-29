namespace ECommerce.Application.DTOs.Carritos;

/// <summary>
/// DTO para respuesta de datos del carrito
/// </summary>
public class CarritoResponseDto
{
    /// <summary>
    /// ID del carrito
    /// </summary>
    public int IdCarrito { get; set; }

    /// <summary>
    /// ID del cliente propietario del carrito
    /// </summary>
    public int IdCliente { get; set; }

    /// <summary>
    /// Fecha de creación del carrito
    /// </summary>
    public DateTime FeCreacion { get; set; }

    /// <summary>
    /// Indica si el carrito está activo
    /// </summary>
    public bool EsActivo { get; set; }

    /// <summary>
    /// Detalles del carrito (productos)
    /// </summary>
    public List<CarritoDetalleResponseDto> Detalles { get; set; } = new();

    /// <summary>
    /// Total del carrito
    /// </summary>
    public decimal Total { get; set; }
}
