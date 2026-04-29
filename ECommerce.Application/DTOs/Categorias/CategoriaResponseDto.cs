namespace ECommerce.Application.DTOs.Categorias;

/// <summary>
/// DTO para respuesta de datos de categoría
/// </summary>
public class CategoriaResponseDto
{
    /// <summary>
    /// ID de la categoría
    /// </summary>
    public int IdCategoria { get; set; }

    /// <summary>
    /// Nombre de la categoría
    /// </summary>
    public string Nombre { get; set; }

    /// <summary>
    /// Descripción de la categoría
    /// </summary>
    public string Descripcion { get; set; }

    /// <summary>
    /// Indica si la categoría está activa
    /// </summary>
    public bool EsActivo { get; set; }
}
