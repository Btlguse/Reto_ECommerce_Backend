using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad CarritoDetalle
/// </summary>
public interface ICarritoDetalleRepository : IRepository<CarritoDetalle>
{
    /// <summary>
    /// Obtiene los detalles de un carrito
    /// </summary>
    Task<IEnumerable<CarritoDetalle>> GetPorCarritoAsync(int idCarrito);

    /// <summary>
    /// Obtiene un detalle específico del carrito
    /// </summary>
    Task<CarritoDetalle?> GetPorCarritoYProductoAsync(int idCarrito, int idProducto);

    /// <summary>
    /// Obtiene detalles del carrito con información del producto
    /// </summary>
    Task<IEnumerable<CarritoDetalle>> GetPorCarritoConProductoAsync(int idCarrito);

    /// <summary>
    /// Elimina todos los detalles de un carrito
    /// </summary>
    Task LimpiarCarritoAsync(int idCarrito);
}
