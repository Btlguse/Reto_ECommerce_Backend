namespace ECommerce.Domain.Entities;

public class Carrito
{
    public int IdCarrito { get; set; }
    public int IdCliente { get; set; }
    public DateTime FeCreacion { get; set; } = DateTime.UtcNow;
    public bool EsActivo { get; set; } = true;

    // Propiedades de navegación
    public virtual Cliente Cliente { get; set; } = null!;
    public virtual ICollection<CarritoDetalle> CarritoDetalles { get; set; } = new List<CarritoDetalle>();
}
