using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Carrito
/// </summary>
public interface ICarritoRepository : IRepository<Carrito>
{
    /// <summary>
    /// Obtiene el carrito activo de un cliente
    /// </summary>
    Task<Carrito?> GetCarritoActivoClienteAsync(int idCliente);

    /// <summary>
    /// Obtiene un carrito con sus detalles
    /// </summary>
    Task<Carrito?> GetConDetallesAsync(int idCarrito);

    /// <summary>
    /// Obtiene carritos de un cliente
    /// </summary>
    Task<IEnumerable<Carrito>> GetCarritosPorClienteAsync(int idCliente);
}
