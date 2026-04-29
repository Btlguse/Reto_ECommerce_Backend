using Microsoft.AspNetCore.Mvc;
using ECommerce.Application.DTOs.Usuarios;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using AutoMapper;
using BCrypt.Net;

namespace ECommerce.API.Controllers;

/// <summary>
/// Controlador para autenticación (login y registro)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtGenerator _jwtGenerator;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthController> _logger;
    private readonly IConfiguration _configuration;

    public AuthController(
        IUnitOfWork unitOfWork,
        IJwtGenerator jwtGenerator,
        IMapper mapper,
        ILogger<AuthController> logger,
        IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _jwtGenerator = jwtGenerator;
        _mapper = mapper;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Autentica un usuario y retorna un token JWT
    /// </summary>
    /// <param name="loginDto">Credenciales del usuario</param>
    /// <returns>Token JWT y datos del usuario</returns>
    /// <response code="200">Login exitoso, retorna token y datos del usuario</response>
    /// <response code="400">Datos de entrada inválidos</response>
    /// <response code="401">Credenciales incorrectas o usuario inactivo</response>
    /// <response code="500">Error del servidor</response>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Buscar usuario por nombre o correo
            var usuario = await _unitOfWork.Usuarios.GetByNombreUsuarioAsync(loginDto.NombreUsuario)
                ?? await _unitOfWork.Usuarios.GetByCorreoAsync(loginDto.NombreUsuario);

            if (usuario == null)
            {
                _logger.LogWarning($"Intento de login con usuario no encontrado: {loginDto.NombreUsuario}");
                return Unauthorized(new { message = "Credenciales inválidas" });
            }

            // Verificar si el usuario está activo
            if (!usuario.EsActivo)
            {
                _logger.LogWarning($"Intento de login con usuario inactivo: {usuario.IdUsuario}");
                return Unauthorized(new { message = "Usuario inactivo" });
            }

            // Verificar contraseña
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Clave, usuario.ClaveHash))
            {
                _logger.LogWarning($"Intento de login con contraseña incorrecta: {usuario.IdUsuario}");
                return Unauthorized(new { message = "Credenciales inválidas" });
            }

            // Generar token JWT
            var token = _jwtGenerator.GenerateToken(usuario.IdUsuario, usuario.NombreUsuario, usuario.Rol?.Nombre ?? "Usuario");

            // Mapear usuario a DTO
            var usuarioDto = _mapper.Map<UsuarioResponseDto>(usuario);

            // Obtener tiempo de expiración
            var expiresInMinutes = int.Parse(_configuration["Jwt:ExpiresInMinutes"] ?? "60");

            var response = new LoginResponseDto
            {
                Token = token,
                Usuario = usuarioDto,
                ExpiresIn = expiresInMinutes
            };

            _logger.LogInformation($"Login exitoso para usuario: {usuario.IdUsuario}");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error en login: {ex.Message}", ex);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Registra un nuevo usuario
    /// </summary>
    /// <param name="registerDto">Datos del nuevo usuario</param>
    /// <returns>Datos del usuario creado</returns>
    /// <response code="201">Usuario registrado exitosamente</response>
    /// <response code="400">Datos inválidos o usuario ya existe</response>
    /// <response code="500">Error del servidor</response>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar si el usuario ya existe
            if (await _unitOfWork.Usuarios.ExisteNombreUsuarioAsync(registerDto.NombreUsuario))
                return BadRequest(new { message = "El nombre de usuario ya existe" });

            if (await _unitOfWork.Usuarios.ExisteCorreoAsync(registerDto.Correo))
                return BadRequest(new { message = "El correo ya está registrado" });

            // Crear nuevo usuario
            var nuevoUsuario = new Usuario
            {
                NombreUsuario = registerDto.NombreUsuario,
                Correo = registerDto.Correo,
                ClaveHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Clave),
                IdRol = registerDto.IdRol ?? 2, // Por defecto rol Cliente (2)
                EsActivo = true,
                FeCreacion = DateTime.UtcNow
            };

            // Agregar usuario al repositorio
            await _unitOfWork.Usuarios.AddAsync(nuevoUsuario);
            await _unitOfWork.SaveChangesAsync();

            // Mapear a DTO
            var usuarioDto = _mapper.Map<UsuarioResponseDto>(nuevoUsuario);

            _logger.LogInformation($"Nuevo usuario registrado: {nuevoUsuario.IdUsuario}");
            return CreatedAtAction(nameof(Register), new { id = nuevoUsuario.IdUsuario }, usuarioDto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error en registro: {ex.Message}", ex);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error interno del servidor" });
        }
    }
}
