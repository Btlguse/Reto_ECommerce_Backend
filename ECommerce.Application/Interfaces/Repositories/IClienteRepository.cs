using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Cliente
/// </summary>
public interface IClienteRepository : IRepository<Cliente>
{
    /// <summary>
    /// Obtiene un cliente por su correo
    /// </summary>
    Task<Cliente?> GetByCorreoAsync(string correo);

    /// <summary>
    /// Obtiene un cliente por su identificación
    /// </summary>
    Task<Cliente?> GetByIdentificacionAsync(string identificacion);

    /// <summary>
    /// Busca clientes por nombre o apellido
    /// </summary>
    Task<IEnumerable<Cliente>> BuscarPorNombreAsync(string nombre);

    /// <summary>
    /// Verifica si existe un cliente con el correo dado
    /// </summary>
    Task<bool> ExisteCorreoAsync(string correo);
}
