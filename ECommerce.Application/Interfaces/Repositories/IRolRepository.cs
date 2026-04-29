using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Rol
/// </summary>
public interface IRolRepository : IRepository<Rol>
{
    /// <summary>
    /// Obtiene un rol por su nombre
    /// </summary>
    Task<Rol?> GetByNombreAsync(string nombre);

    /// <summary>
    /// Obtiene todos los roles disponibles
    /// </summary>
    Task<IEnumerable<Rol>> GetRolesAsync();
}
