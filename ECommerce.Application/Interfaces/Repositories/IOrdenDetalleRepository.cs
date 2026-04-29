using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad OrdenDetalle
/// </summary>
public interface IOrdenDetalleRepository : IRepository<OrdenDetalle>
{
    /// <summary>
    /// Obtiene los detalles de una orden
    /// </summary>
    Task<IEnumerable<OrdenDetalle>> GetPorOrdenAsync(int idOrden);

    /// <summary>
    /// Obtiene detalles de una orden con información del producto
    /// </summary>
    Task<IEnumerable<OrdenDetalle>> GetPorOrdenConProductoAsync(int idOrden);
}
