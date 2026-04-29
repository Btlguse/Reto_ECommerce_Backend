namespace ECommerce.Application.DTOs.Productos;

/// <summary>
/// DTO para crear un nuevo producto (Admin)
/// </summary>
public class CreateProductoDto
{
    /// <summary>
    /// Nombre del producto
    /// </summary>
    public string Nombre { get; set; }

    /// <summary>
    /// Descripción del producto
    /// </summary>
    public string Descripcion { get; set; }

    /// <summary>
    /// Precio del producto
    /// </summary>
    public decimal Precio { get; set; }

    /// <summary>
    /// Stock inicial
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// ID de la categoría
    /// </summary>
    public int IdCategoria { get; set; }

    /// <summary>
    /// Código SKU (único)
    /// </summary>
    public string CodigoSku { get; set; }
}
