namespace ECommerce.Application.DTOs.Productos;

/// <summary>
/// DTO para respuesta de datos de producto
/// </summary>
public class ProductoResponseDto
{
    /// <summary>
    /// ID del producto
    /// </summary>
    public int IdProducto { get; set; }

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
    /// Nombre de la categoría
    /// </summary>
    public string NombreCategoria { get; set; }

    /// <summary>
    /// Código SKU del producto
    /// </summary>
    public string CodigoSku { get; set; }

    /// <summary>
    /// Indica si el producto está activo
    /// </summary>
    public bool EsActivo { get; set; }

    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime FeCreacion { get; set; }
}
