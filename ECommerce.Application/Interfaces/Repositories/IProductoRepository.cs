using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Producto
/// </summary>
public interface IProductoRepository : IRepository<Producto>
{
    /// <summary>
    /// Obtiene productos por categoría
    /// </summary>
    Task<IEnumerable<Producto>> GetByCategoriaAsync(int idCategoria);

    /// <summary>
    /// Obtiene productos activos
    /// </summary>
    Task<IEnumerable<Producto>> GetActivosAsync();

    /// <summary>
    /// Busca productos por nombre
    /// </summary>
    Task<IEnumerable<Producto>> BuscarPorNombreAsync(string nombre);

    /// <summary>
    /// Obtiene un producto por su código SKU
    /// </summary>
    Task<Producto?> GetByCodigoSkuAsync(string codigoSku);

    /// <summary>
    /// Verifica disponibilidad de stock
    /// </summary>
    Task<bool> TieneStockAsync(int idProducto, int cantidad);
}
