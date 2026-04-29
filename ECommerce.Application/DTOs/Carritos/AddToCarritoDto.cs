namespace ECommerce.Application.DTOs.Carritos;

/// <summary>
/// DTO para agregar productos al carrito
/// </summary>
public class AddToCarritoDto
{
    /// <summary>
    /// ID del producto a agregar
    /// </summary>
    public int IdProducto { get; set; }

    /// <summary>
    /// Cantidad del producto a agregar
    /// </summary>
    public int Cantidad { get; set; }
}
