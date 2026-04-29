using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para Auditoría
/// </summary>
public class AuditoriaRepository : Repository<Auditoria>, IAuditoriaRepository
{
    public AuditoriaRepository(EcommerceDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Auditoria>> GetPorTablaAsync(string nombreTabla)
    {
        return await _dbSet
            .Where(a => a.Tabla == nombreTabla)
            .OrderByDescending(a => a.FeEvento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Auditoria>> GetPorUsuarioAsync(string usuario)
    {
        return await _dbSet
            .Where(a => a.Usuario == usuario)
            .OrderByDescending(a => a.FeEvento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Auditoria>> GetPorRegistroAsync(string tabla, int registroId)
    {
        return await _dbSet
            .Where(a => a.Tabla == tabla && a.RegistroId == registroId)
            .OrderByDescending(a => a.FeEvento)
            .ToListAsync();
    }

    public async Task<IEnumerable<Auditoria>> GetPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
    {
        return await _dbSet
            .Where(a => a.FeEvento >= fechaInicio && a.FeEvento <= fechaFin)
            .OrderByDescending(a => a.FeEvento)
            .ToListAsync();
    }
}
