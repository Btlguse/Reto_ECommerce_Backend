using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para Producto
/// </summary>
public class ProductoRepository : Repository<Producto>, IProductoRepository
{
    public ProductoRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Producto>> GetByCategoriaAsync(int idCategoria)
    {
        return await _dbSet
            .Where(p => p.IdCategoria == idCategoria && p.EsActivo)
            .ToListAsync();
    }

    public async Task<IEnumerable<Producto>> GetActivosAsync()
    {
        return await _dbSet.Where(p => p.EsActivo).ToListAsync();
    }

    public async Task<IEnumerable<Producto>> BuscarPorNombreAsync(string nombre)
    {
        return await _dbSet
            .Where(p => p.Nombre.Contains(nombre) && p.EsActivo)
            .ToListAsync();
    }

    public async Task<Producto?> GetByCodigoSkuAsync(string codigoSku)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.CodigoSku == codigoSku);
    }

    public async Task<bool> TieneStockAsync(int idProducto, int cantidad)
    {
        var producto = await GetByIdAsync(idProducto);
        return producto != null && producto.Stock >= cantidad;
    }
}
