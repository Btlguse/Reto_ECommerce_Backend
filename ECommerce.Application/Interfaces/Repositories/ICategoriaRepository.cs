using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Categoría
/// </summary>
public interface ICategoriaRepository : IRepository<Categoria>
{
    /// <summary>
    /// Obtiene categorías activas
    /// </summary>
    Task<IEnumerable<Categoria>> GetActivasAsync();

    /// <summary>
    /// Busca una categoría por nombre
    /// </summary>
    Task<Categoria?> GetByNombreAsync(string nombre);

    /// <summary>
    /// Obtiene categorías con sus productos
    /// </summary>
    Task<IEnumerable<Categoria>> GetConProductosAsync();
}
