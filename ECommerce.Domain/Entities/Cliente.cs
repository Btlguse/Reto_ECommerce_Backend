namespace ECommerce.Domain.Entities;

public class Cliente
{
    public int IdCliente { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public string Identificacion { get; set; } = string.Empty;
    public DateTime FeCreacion { get; set; } = DateTime.UtcNow;
    public bool EsActivo { get; set; } = true;

    // Propiedades de navegación
    public virtual ICollection<Carrito> Carritos { get; set; } = new List<Carrito>();
    public virtual ICollection<Orden> Ordenes { get; set; } = new List<Orden>();
}
