using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para Orden
/// </summary>
public class OrdenRepository : Repository<Orden>, IOrdenRepository
{
    public OrdenRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Orden>> GetOrdenesPorClienteAsync(int idCliente)
    {
        return await _dbSet
            .Where(o => o.IdCliente == idCliente)
            .OrderByDescending(o => o.FeOrden)
            .ToListAsync();
    }

    public async Task<Orden?> GetConDetallesAsync(int idOrden)
    {
        return await _dbSet
            .Include(o => o.OrdenDetalles)
            .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(o => o.IdOrden == idOrden);
    }

    public async Task<Orden?> GetPorCodigoAsync(string codigoOrden)
    {
        return await _dbSet
            .FirstOrDefaultAsync(o => o.CodigoOrden == codigoOrden);
    }

    public async Task<IEnumerable<Orden>> GetPorEstadoAsync(string estado)
    {
        return await _dbSet
            .Where(o => o.Estado == estado)
            .OrderByDescending(o => o.FeOrden)
            .ToListAsync();
    }

    public async Task<string> GenerarCodigoOrdenAsync()
    {
        var fecha = DateTime.UtcNow;
        var secuencial = await _dbSet.CountAsync() + 1;
        return $"ORD-{fecha:yyyyMMdd}-{secuencial:D6}";
    }
}
