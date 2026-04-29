using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs.Usuarios;

namespace ECommerce.Application.Mappings;

/// <summary>
/// AutoMapper profile para mapear entre Usuario y sus DTOs
/// </summary>
public class UsuarioProfile : Profile
{
    public UsuarioProfile()
    {
        // Mapeo de RegisterDto → Usuario (sin mapear ClaveHash)
        CreateMap<RegisterDto, Usuario>()
            .ForMember(dest => dest.ClaveHash, opt => opt.Ignore())
            .ForMember(dest => dest.IdUsuario, opt => opt.Ignore())
            .ForMember(dest => dest.FeCreacion, opt => opt.Ignore())
            .ForMember(dest => dest.Rol, opt => opt.Ignore());

        // Mapeo de Usuario → UsuarioResponseDto (incluyendo el nombre del rol)
        CreateMap<Usuario, UsuarioResponseDto>()
            .ForMember(dest => dest.NombreRol, opt => opt.MapFrom(src => src.Rol != null ? src.Rol.Nombre : ""));

        // Mapeo bidireccional para LoginDto
        CreateMap<LoginDto, Usuario>().ReverseMap();
    }
}
