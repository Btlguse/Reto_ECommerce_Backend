namespace ECommerce.Application.DTOs.Ordenes;

/// <summary>
/// DTO para respuesta de detalle de orden
/// </summary>
public class OrdenDetalleResponseDto
{
    /// <summary>
    /// ID del detalle de orden
    /// </summary>
    public int IdOrdenDetalle { get; set; }

    /// <summary>
    /// ID del producto
    /// </summary>
    public int IdProducto { get; set; }

    /// <summary>
    /// Nombre del producto
    /// </summary>
    public string NombreProducto { get; set; }

    /// <summary>
    /// Cantidad del producto ordenado
    /// </summary>
    public int Cantidad { get; set; }

    /// <summary>
    /// Precio unitario en el momento de la compra
    /// </summary>
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// Subtotal (cantidad * precio unitario)
    /// </summary>
    public decimal Subtotal { get; set; }
}
