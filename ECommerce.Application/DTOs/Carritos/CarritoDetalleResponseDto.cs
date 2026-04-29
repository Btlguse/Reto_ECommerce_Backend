namespace ECommerce.Application.DTOs.Carritos;

/// <summary>
/// DTO para respuesta de detalle de carrito
/// </summary>
public class CarritoDetalleResponseDto
{
    /// <summary>
    /// ID del detalle de carrito
    /// </summary>
    public int IdCarritoDetalle { get; set; }

    /// <summary>
    /// ID del producto
    /// </summary>
    public int IdProducto { get; set; }

    /// <summary>
    /// Nombre del producto
    /// </summary>
    public string NombreProducto { get; set; }

    /// <summary>
    /// Cantidad del producto en el carrito
    /// </summary>
    public int Cantidad { get; set; }

    /// <summary>
    /// Precio unitario del producto
    /// </summary>
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// Subtotal del detalle (cantidad * precio unitario)
    /// </summary>
    public decimal Subtotal => Cantidad * PrecioUnitario;
}
