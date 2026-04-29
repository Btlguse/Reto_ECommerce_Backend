using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para CarritoDetalle
/// </summary>
public class CarritoDetalleRepository : Repository<CarritoDetalle>, ICarritoDetalleRepository
{
    public CarritoDetalleRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CarritoDetalle>> GetPorCarritoAsync(int idCarrito)
    {
        return await _dbSet
            .Where(d => d.IdCarrito == idCarrito)
            .ToListAsync();
    }

    public async Task<CarritoDetalle?> GetPorCarritoYProductoAsync(int idCarrito, int idProducto)
    {
        return await _dbSet
            .FirstOrDefaultAsync(d => d.IdCarrito == idCarrito && d.IdProducto == idProducto);
    }

    public async Task<IEnumerable<CarritoDetalle>> GetPorCarritoConProductoAsync(int idCarrito)
    {
        return await _dbSet
            .Include(d => d.Producto)
            .Where(d => d.IdCarrito == idCarrito)
            .ToListAsync();
    }

    public async Task LimpiarCarritoAsync(int idCarrito)
    {
        var detalles = await GetPorCarritoAsync(idCarrito);
        DeleteRange(detalles);
        await _context.SaveChangesAsync();
    }
}
