namespace ECommerce.Domain.Entities;

public class Auditoria
{
    public int IdAuditoria { get; set; }
    public string Tabla { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public int RegistroId { get; set; }
    public string? DatosAnteriores { get; set; }
    public string? DatosNuevos { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public DateTime FeEvento { get; set; } = DateTime.UtcNow;
}
