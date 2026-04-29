using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para Rol
/// </summary>
public class RolRepository : Repository<Rol>, IRolRepository
{
    public RolRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<Rol?> GetByNombreAsync(string nombre)
    {
        return await _dbSet.FirstOrDefaultAsync(r => r.Nombre == nombre);
    }

    public async Task<IEnumerable<Rol>> GetRolesAsync()
    {
        return await _dbSet.ToListAsync();
    }
}
