namespace ECommerce.Domain.Entities;

public class OrdenDetalle
{
    public int IdOrdenDetalle { get; set; }
    public int IdOrden { get; set; }
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }

    // Propiedades de navegación
    public virtual Orden Orden { get; set; } = null!;
    public virtual Producto Producto { get; set; } = null!;
}
