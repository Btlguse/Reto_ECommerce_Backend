using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs.Roles;

namespace ECommerce.Application.Mappings;

/// <summary>
/// AutoMapper profile para mapear entre Rol y sus DTOs
/// </summary>
public class RolProfile : Profile
{
    public RolProfile()
    {
        // Mapeo de Rol → RolResponseDto
        CreateMap<Rol, RolResponseDto>();

        // Mapeo bidireccional
        CreateMap<RolResponseDto, Rol>();
    }
}
