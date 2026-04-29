namespace ECommerce.Domain.Entities;

public class Orden
{
    public int IdOrden { get; set; }
    public string CodigoOrden { get; set; } = string.Empty;
    public int IdCliente { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "PENDIENTE";
    public DateTime FeOrden { get; set; } = DateTime.UtcNow;

    // Propiedades de navegación
    public virtual Cliente Cliente { get; set; } = null!;
    public virtual ICollection<OrdenDetalle> OrdenDetalles { get; set; } = new List<OrdenDetalle>();
}
