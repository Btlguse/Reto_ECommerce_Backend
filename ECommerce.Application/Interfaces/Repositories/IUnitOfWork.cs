namespace ECommerce.Application.Interfaces.Repositories;

/// <summary>
/// Patrón Unit of Work para coordinar múltiples repositorios y transacciones
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Repositorio de Usuarios
    /// </summary>
    IUsuarioRepository Usuarios { get; }

    /// <summary>
    /// Repositorio de Roles
    /// </summary>
    IRolRepository Roles { get; }

    /// <summary>
    /// Repositorio de Productos
    /// </summary>
    IProductoRepository Productos { get; }

    /// <summary>
    /// Repositorio de Categorías
    /// </summary>
    ICategoriaRepository Categorias { get; }

    /// <summary>
    /// Repositorio de Clientes
    /// </summary>
    IClienteRepository Clientes { get; }

    /// <summary>
    /// Repositorio de Carritos
    /// </summary>
    ICarritoRepository Carritos { get; }

    /// <summary>
    /// Repositorio de Detalles de Carrito
    /// </summary>
    ICarritoDetalleRepository CarritoDetalles { get; }

    /// <summary>
    /// Repositorio de Órdenes
    /// </summary>
    IOrdenRepository Ordenes { get; }

    /// <summary>
    /// Repositorio de Detalles de Orden
    /// </summary>
    IOrdenDetalleRepository OrdenDetalles { get; }

    /// <summary>
    /// Repositorio de Auditoría
    /// </summary>
    IAuditoriaRepository Auditorias { get; }

    /// <summary>
    /// Guarda todos los cambios de forma transaccional
    /// </summary>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Inicia una transacción
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Confirma la transacción actual
    /// </summary>
    Task CommitAsync();

    /// <summary>
    /// Revierte la transacción actual
    /// </summary>
    Task RollbackAsync();
}
