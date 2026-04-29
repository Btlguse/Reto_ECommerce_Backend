using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para Categoría
/// </summary>
public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Categoria>> GetActivasAsync()
    {
        return await _dbSet.Where(c => c.EsActivo).ToListAsync();
    }

    public async Task<Categoria?> GetByNombreAsync(string nombre)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Nombre == nombre);
    }

    public async Task<IEnumerable<Categoria>> GetConProductosAsync()
    {
        return await _dbSet
            .Include(c => c.Productos)
            .Where(c => c.EsActivo)
            .ToListAsync();
    }
}
