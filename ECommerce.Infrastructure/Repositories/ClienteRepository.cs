using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para Cliente
/// </summary>
public class ClienteRepository : Repository<Cliente>, IClienteRepository
{
    public ClienteRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<Cliente?> GetByCorreoAsync(string correo)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Correo == correo);
    }

    public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Identificacion == identificacion);
    }

    public async Task<IEnumerable<Cliente>> BuscarPorNombreAsync(string nombre)
    {
        return await _dbSet
            .Where(c => c.Nombres.Contains(nombre) || c.Apellidos.Contains(nombre))
            .ToListAsync();
    }

    public async Task<bool> ExisteCorreoAsync(string correo)
    {
        return await _dbSet.AnyAsync(c => c.Correo == correo);
    }
}
