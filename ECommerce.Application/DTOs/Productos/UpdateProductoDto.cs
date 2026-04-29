namespace ECommerce.Application.DTOs.Productos;

/// <summary>
/// DTO para actualizar un producto (Admin)
/// </summary>
public class UpdateProductoDto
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
    /// Stock disponible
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

    /// <summary>
    /// Indica si el producto está activo
    /// </summary>
    public bool EsActivo { get; set; }
}
