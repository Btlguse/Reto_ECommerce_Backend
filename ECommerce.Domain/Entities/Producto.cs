namespace ECommerce.Domain.Entities;

public class Producto
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int IdCategoria { get; set; }
    public string CodigoSku { get; set; } = string.Empty;
    public bool EsActivo { get; set; } = true;
    public DateTime FeCreacion { get; set; } = DateTime.UtcNow;

    // Propiedades de navegación
    public virtual Categoria Categoria { get; set; } = null!;
    public virtual ICollection<CarritoDetalle> CarritoDetalles { get; set; } = new List<CarritoDetalle>();
    public virtual ICollection<OrdenDetalle> OrdenDetalles { get; set; } = new List<OrdenDetalle>();
}
