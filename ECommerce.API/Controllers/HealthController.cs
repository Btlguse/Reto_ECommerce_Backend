using ECommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Controllers;

/// <summary>
/// Endpoint de verificación de salud de la API y conectividad con BD
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly EcommerceDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(EcommerceDbContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Verifica el estado de la API y la conexión a la base de datos
    /// </summary>
    /// <returns>Estado de salud de la aplicación</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetHealth()
    {
        try
        {
            _logger.LogInformation("Health check iniciado");

            // Intenta verificar la conexión a la BD
            var canConnect = await _context.Database.CanConnectAsync();

            if (canConnect)
            {
                // Intenta contar registros en una tabla para verificar que funciona correctamente
                var rolesCount = await _context.Roles.CountAsync();
                var usuariosCount = await _context.Usuarios.CountAsync();
                var clientesCount = await _context.Clientes.CountAsync();

                _logger.LogInformation("Health check exitoso. BD accesible.");

                return Ok(new
                {
                    status = "healthy",
                    message = "API y Base de datos están funcionando correctamente",
                    database = "connected",
                    timestamp = DateTime.UtcNow,
                    tables = new
                    {
                        roles = rolesCount,
                        usuarios = usuariosCount,
                        clientes = clientesCount
                    }
                });
            }

            _logger.LogWarning("Health check: No se puede conectar a la BD");
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "unhealthy",
                message = "No se puede conectar a la base de datos",
                database = "disconnected",
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en health check: {Message}", ex.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                status = "error",
                message = "Error al verificar la salud de la aplicación",
                error = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }
}
