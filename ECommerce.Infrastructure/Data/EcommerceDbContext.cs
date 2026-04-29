using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public class EcommerceDbContext : DbContext
{
    public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
    {
    }

    // DbSets para todas las entidades
    public DbSet<Rol> Roles { get; set; } = null!;
    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Cliente> Clientes { get; set; } = null!;
    public DbSet<Categoria> Categorias { get; set; } = null!;
    public DbSet<Producto> Productos { get; set; } = null!;
    public DbSet<Carrito> Carritos { get; set; } = null!;
    public DbSet<CarritoDetalle> CarritoDetalles { get; set; } = null!;
    public DbSet<Orden> Ordenes { get; set; } = null!;
    public DbSet<OrdenDetalle> OrdenDetalles { get; set; } = null!;
    public DbSet<Auditoria> Auditorias { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tabla: sc_rol
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.ToTable("sc_rol");
            entity.HasKey(e => e.IdRol);
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(e => e.Descripcion)
                .HasColumnName("descripcion")
                .HasColumnType("text");
            entity.HasIndex(e => e.Nombre).IsUnique();
        });

        // Tabla: sc_usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("sc_usuario");
            entity.HasKey(e => e.IdUsuario);
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.NombreUsuario)
                .HasColumnName("nombre_usuario")
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(e => e.Correo)
                .HasColumnName("correo")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.ClaveHash)
                .HasColumnName("clave_hash")
                .HasColumnType("text")
                .IsRequired();
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.EsActivo)
                .HasColumnName("es_activo")
                .HasDefaultValue(true);
            entity.Property(e => e.FeCreacion)
                .HasColumnName("fe_creacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.NombreUsuario).IsUnique();
            entity.HasIndex(e => e.Correo).IsUnique();
            entity.HasIndex(e => e.IdRol);

            entity.HasOne(e => e.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(e => e.IdRol)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tabla: gn_cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("gn_cliente");
            entity.HasKey(e => e.IdCliente);
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.Nombres)
                .HasColumnName("nombres")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Apellidos)
                .HasColumnName("apellidos")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Correo)
                .HasColumnName("correo")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Telefono)
                .HasColumnName("telefono")
                .HasMaxLength(20);
            entity.Property(e => e.Direccion)
                .HasColumnName("direccion")
                .HasColumnType("text");
            entity.Property(e => e.Identificacion)
                .HasColumnName("identificacion")
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(e => e.FeCreacion)
                .HasColumnName("fe_creacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EsActivo)
                .HasColumnName("es_activo")
                .HasDefaultValue(true);

            entity.HasIndex(e => e.Correo).IsUnique();
            entity.HasIndex(e => e.Identificacion).IsUnique();
        });

        // Tabla: pr_categoria
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("pr_categoria");
            entity.HasKey(e => e.IdCategoria);
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Descripcion)
                .HasColumnName("descripcion")
                .HasColumnType("text");
            entity.Property(e => e.EsActivo)
                .HasColumnName("es_activo")
                .HasDefaultValue(true);

            entity.HasIndex(e => e.Nombre).IsUnique();
        });

        // Tabla: pr_producto
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("pr_producto");
            entity.HasKey(e => e.IdProducto);
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(200)
                .IsRequired();
            entity.Property(e => e.Descripcion)
                .HasColumnName("descripcion")
                .HasColumnType("text");
            entity.Property(e => e.Precio)
                .HasColumnName("precio")
                .HasColumnType("numeric(12,2)")
                .IsRequired();
            entity.Property(e => e.Stock)
                .HasColumnName("stock")
                .IsRequired();
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.CodigoSku)
                .HasColumnName("codigo_sku")
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(e => e.EsActivo)
                .HasColumnName("es_activo")
                .HasDefaultValue(true);
            entity.Property(e => e.FeCreacion)
                .HasColumnName("fe_creacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.CodigoSku).IsUnique();
            entity.HasIndex(e => e.IdCategoria);

            entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(e => e.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tabla: tr_carrito
        modelBuilder.Entity<Carrito>(entity =>
        {
            entity.ToTable("tr_carrito");
            entity.HasKey(e => e.IdCarrito);
            entity.Property(e => e.IdCarrito).HasColumnName("id_carrito");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.FeCreacion)
                .HasColumnName("fe_creacion")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EsActivo)
                .HasColumnName("es_activo")
                .HasDefaultValue(true);

            entity.HasIndex(e => e.IdCliente);

            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Carritos)
                .HasForeignKey(e => e.IdCliente)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Tabla: tr_carrito_detalle
        modelBuilder.Entity<CarritoDetalle>(entity =>
        {
            entity.ToTable("tr_carrito_detalle");
            entity.HasKey(e => e.IdCarritoDetalle);
            entity.Property(e => e.IdCarritoDetalle).HasColumnName("id_carrito_detalle");
            entity.Property(e => e.IdCarrito).HasColumnName("id_carrito");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Cantidad)
                .HasColumnName("cantidad")
                .IsRequired();
            entity.Property(e => e.PrecioUnitario)
                .HasColumnName("precio_unitario")
                .HasColumnType("numeric(12,2)")
                .IsRequired();

            entity.HasIndex(e => e.IdCarrito);
            entity.HasIndex(e => e.IdProducto);

            entity.HasOne(e => e.Carrito)
                .WithMany(c => c.CarritoDetalles)
                .HasForeignKey(e => e.IdCarrito)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Producto)
                .WithMany(p => p.CarritoDetalles)
                .HasForeignKey(e => e.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tabla: tr_orden
        modelBuilder.Entity<Orden>(entity =>
        {
            entity.ToTable("tr_orden");
            entity.HasKey(e => e.IdOrden);
            entity.Property(e => e.IdOrden).HasColumnName("id_orden");
            entity.Property(e => e.CodigoOrden)
                .HasColumnName("codigo_orden")
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.Total)
                .HasColumnName("total")
                .HasColumnType("numeric(14,2)")
                .IsRequired();
            entity.Property(e => e.Estado)
                .HasColumnName("estado")
                .HasMaxLength(20)
                .HasDefaultValue("PENDIENTE");
            entity.Property(e => e.FeOrden)
                .HasColumnName("fe_orden")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.CodigoOrden).IsUnique();
            entity.HasIndex(e => e.IdCliente);

            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Ordenes)
                .HasForeignKey(e => e.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tabla: tr_orden_detalle
        modelBuilder.Entity<OrdenDetalle>(entity =>
        {
            entity.ToTable("tr_orden_detalle");
            entity.HasKey(e => e.IdOrdenDetalle);
            entity.Property(e => e.IdOrdenDetalle).HasColumnName("id_orden_detalle");
            entity.Property(e => e.IdOrden).HasColumnName("id_orden");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Cantidad)
                .HasColumnName("cantidad")
                .IsRequired();
            entity.Property(e => e.PrecioUnitario)
                .HasColumnName("precio_unitario")
                .HasColumnType("numeric(12,2)")
                .IsRequired();
            entity.Property(e => e.Subtotal)
                .HasColumnName("subtotal")
                .HasColumnType("numeric(14,2)")
                .IsRequired();

            entity.HasIndex(e => e.IdOrden);
            entity.HasIndex(e => e.IdProducto);

            entity.HasOne(e => e.Orden)
                .WithMany(o => o.OrdenDetalles)
                .HasForeignKey(e => e.IdOrden)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Producto)
                .WithMany(p => p.OrdenDetalles)
                .HasForeignKey(e => e.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tabla: gn_auditoria
        modelBuilder.Entity<Auditoria>(entity =>
        {
            entity.ToTable("gn_auditoria");
            entity.HasKey(e => e.IdAuditoria);
            entity.Property(e => e.IdAuditoria).HasColumnName("id_auditoria");
            entity.Property(e => e.Tabla)
                .HasColumnName("tabla")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.Accion)
                .HasColumnName("accion")
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(e => e.RegistroId)
                .HasColumnName("registro_id")
                .IsRequired();
            entity.Property(e => e.DatosAnteriores)
                .HasColumnName("datos_anteriores")
                .HasColumnType("jsonb");
            entity.Property(e => e.DatosNuevos)
                .HasColumnName("datos_nuevos")
                .HasColumnType("jsonb");
            entity.Property(e => e.Usuario)
                .HasColumnName("usuario")
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.FeEvento)
                .HasColumnName("fe_evento")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => new { e.Tabla, e.FeEvento });
        });
    }
}
