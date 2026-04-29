namespace ECommerce.Domain.Entities;

public class CarritoDetalle
{
    public int IdCarritoDetalle { get; set; }
    public int IdCarrito { get; set; }
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    // Propiedades de navegación
    public virtual Carrito Carrito { get; set; } = null!;
    public virtual Producto Producto { get; set; } = null!;
}
