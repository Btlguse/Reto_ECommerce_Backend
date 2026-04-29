using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Usuario
/// </summary>
public interface IUsuarioRepository : IRepository<Usuario>
{
    /// <summary>
    /// Obtiene un usuario por su nombre
    /// </summary>
    Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario);

    /// <summary>
    /// Obtiene un usuario por su correo
    /// </summary>
    Task<Usuario?> GetByCorreoAsync(string correo);

    /// <summary>
    /// Verifica si existe un usuario con el nombre dado
    /// </summary>
    Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario);

    /// <summary>
    /// Verifica si existe un usuario con el correo dado
    /// </summary>
    Task<bool> ExisteCorreoAsync(string correo);
}
