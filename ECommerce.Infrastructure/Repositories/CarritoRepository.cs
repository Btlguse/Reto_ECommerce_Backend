using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para Carrito
/// </summary>
public class CarritoRepository : Repository<Carrito>, ICarritoRepository
{
    public CarritoRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<Carrito?> GetCarritoActivoClienteAsync(int idCliente)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.IdCliente == idCliente && c.EsActivo);
    }

    public async Task<Carrito?> GetConDetallesAsync(int idCarrito)
    {
        return await _dbSet
            .Include(c => c.CarritoDetalles)
            .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(c => c.IdCarrito == idCarrito);
    }

    public async Task<IEnumerable<Carrito>> GetCarritosPorClienteAsync(int idCliente)
    {
        return await _dbSet
            .Where(c => c.IdCliente == idCliente)
            .Include(c => c.CarritoDetalles)
            .ToListAsync();
    }
}
