using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Infrastructure.Repositories;

/// <summary>
/// Implementación del patrón Unit of Work para coordinar repositorios y transacciones
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly EcommerceDbContext _context;

    private IUsuarioRepository? _usuariosRepository;
    private IRolRepository? _rolesRepository;
    private IProductoRepository? _productosRepository;
    private ICategoriaRepository? _categoriasRepository;
    private IClienteRepository? _clientesRepository;
    private ICarritoRepository? _carritosRepository;
    private ICarritoDetalleRepository? _carritoDetallesRepository;
    private IOrdenRepository? _ordenesRepository;
    private IOrdenDetalleRepository? _ordenDetallesRepository;
    private IAuditoriaRepository? _auditoriasRepository;

    private IDbContextTransaction? _transaction;

    public UnitOfWork(EcommerceDbContext context)
    {
        _context = context;
    }

    public IUsuarioRepository Usuarios => _usuariosRepository ??= new UsuarioRepository(_context);
    public IRolRepository Roles => _rolesRepository ??= new RolRepository(_context);
    public IProductoRepository Productos => _productosRepository ??= new ProductoRepository(_context);
    public ICategoriaRepository Categorias => _categoriasRepository ??= new CategoriaRepository(_context);
    public IClienteRepository Clientes => _clientesRepository ??= new ClienteRepository(_context);
    public ICarritoRepository Carritos => _carritosRepository ??= new CarritoRepository(_context);
    public ICarritoDetalleRepository CarritoDetalles => _carritoDetallesRepository ??= new CarritoDetalleRepository(_context);
    public IOrdenRepository Ordenes => _ordenesRepository ??= new OrdenRepository(_context);
    public IOrdenDetalleRepository OrdenDetalles => _ordenDetallesRepository ??= new OrdenDetalleRepository(_context);
    public IAuditoriaRepository Auditorias => _auditoriasRepository ??= new AuditoriaRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            await _transaction?.CommitAsync()!;
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        try
        {
            await _transaction?.RollbackAsync()!;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }
}
