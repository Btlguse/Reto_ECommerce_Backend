using System.Linq.Expressions;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Interfaz genérica para acceso a datos (patrón Repository)
/// </summary>
/// <typeparam name="T">Tipo de entidad</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Obtiene una entidad por su ID
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Obtiene todas las entidades
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Obtiene entidades según un criterio
    /// </summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Obtiene la primera entidad que cumple el criterio
    /// </summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Agrega una nueva entidad
    /// </summary>
    Task AddAsync(T entity);

    /// <summary>
    /// Agrega múltiples entidades
    /// </summary>
    Task AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// Actualiza una entidad existente
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Actualiza múltiples entidades
    /// </summary>
    void UpdateRange(IEnumerable<T> entities);

    /// <summary>
    /// Elimina una entidad
    /// </summary>
    void Delete(T entity);

    /// <summary>
    /// Elimina múltiples entidades
    /// </summary>
    void DeleteRange(IEnumerable<T> entities);

    /// <summary>
    /// Verifica si existe una entidad que cumple el criterio
    /// </summary>
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Cuenta las entidades que cumplen el criterio
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
}
