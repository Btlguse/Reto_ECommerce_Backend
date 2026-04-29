namespace ECommerce.Application.DTOs.Ordenes;

/// <summary>
/// DTO para respuesta de datos de orden
/// </summary>
public class OrdenResponseDto
{
    /// <summary>
    /// ID de la orden
    /// </summary>
    public int IdOrden { get; set; }

    /// <summary>
    /// Código único de la orden
    /// </summary>
    public string CodigoOrden { get; set; }

    /// <summary>
    /// ID del cliente que realizó la orden
    /// </summary>
    public int IdCliente { get; set; }

    /// <summary>
    /// Total de la orden
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// Estado de la orden (PENDIENTE, CONFIRMADA, ENVIADA, ENTREGADA, CANCELADA)
    /// </summary>
    public string Estado { get; set; }

    /// <summary>
    /// Fecha de la orden
    /// </summary>
    public DateTime FeOrden { get; set; }

    /// <summary>
    /// Detalles de la orden
    /// </summary>
    public List<OrdenDetalleResponseDto> Detalles { get; set; } = new();
}
