namespace ECommerce.Application.DTOs.Categorias;

/// <summary>
/// DTO para crear una nueva categoría (Admin)
/// </summary>
public class CreateCategoriaDto
{
    /// <summary>
    /// Nombre de la categoría
    /// </summary>
    public string Nombre { get; set; }

    /// <summary>
    /// Descripción de la categoría
    /// </summary>
    public string Descripcion { get; set; }
}
