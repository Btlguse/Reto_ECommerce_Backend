using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Repositorio específico para entidad Auditoría
/// </summary>
public interface IAuditoriaRepository : IRepository<Auditoria>
{
    /// <summary>
    /// Obtiene registros de auditoría por tabla
    /// </summary>
    Task<IEnumerable<Auditoria>> GetPorTablaAsync(string nombreTabla);

    /// <summary>
    /// Obtiene registros de auditoría por usuario
    /// </summary>
    Task<IEnumerable<Auditoria>> GetPorUsuarioAsync(string usuario);

    /// <summary>
    /// Obtiene auditorías de un registro específico
    /// </summary>
    Task<IEnumerable<Auditoria>> GetPorRegistroAsync(string tabla, int registroId);

    /// <summary>
    /// Obtiene auditorías en un rango de fechas
    /// </summary>
    Task<IEnumerable<Auditoria>> GetPorRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
}
