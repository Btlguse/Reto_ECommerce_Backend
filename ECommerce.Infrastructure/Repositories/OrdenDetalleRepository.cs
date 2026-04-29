using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para OrdenDetalle
/// </summary>
public class OrdenDetalleRepository : Repository<OrdenDetalle>, IOrdenDetalleRepository
{
    public OrdenDetalleRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<OrdenDetalle>> GetPorOrdenAsync(int idOrden)
    {
        return await _dbSet
            .Where(d => d.IdOrden == idOrden)
            .ToListAsync();
    }

    public async Task<IEnumerable<OrdenDetalle>> GetPorOrdenConProductoAsync(int idOrden)
    {
        return await _dbSet
            .Include(d => d.Producto)
            .Where(d => d.IdOrden == idOrden)
            .ToListAsync();
    }
}
