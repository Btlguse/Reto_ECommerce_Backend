using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Orden
/// </summary>
public interface IOrdenRepository : IRepository<Orden>
{
    /// <summary>
    /// Obtiene órdenes de un cliente
    /// </summary>
    Task<IEnumerable<Orden>> GetOrdenesPorClienteAsync(int idCliente);

    /// <summary>
    /// Obtiene una orden con sus detalles
    /// </summary>
    Task<Orden?> GetConDetallesAsync(int idOrden);

    /// <summary>
    /// Obtiene una orden por su código
    /// </summary>
    Task<Orden?> GetPorCodigoAsync(string codigoOrden);

    /// <summary>
    /// Obtiene órdenes por estado
    /// </summary>
    Task<IEnumerable<Orden>> GetPorEstadoAsync(string estado);

    /// <summary>
    /// Genera el siguiente código de orden
    /// </summary>
    Task<string> GenerarCodigoOrdenAsync();
}
