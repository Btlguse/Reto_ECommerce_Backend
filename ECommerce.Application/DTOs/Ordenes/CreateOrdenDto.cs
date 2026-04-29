namespace ECommerce.Application.DTOs.Ordenes;

/// <summary>
/// DTO para crear una nueva orden desde el carrito
/// </summary>
public class CreateOrdenDto
{
    /// <summary>
    /// ID del carrito a convertir en orden
    /// </summary>
    public int IdCarrito { get; set; }
}
