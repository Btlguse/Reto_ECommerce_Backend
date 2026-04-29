using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs.Categorias;

namespace ECommerce.Application.Mappings;

/// <summary>
/// AutoMapper profile para mapear entre Categoria y sus DTOs
/// </summary>
public class CategoriaProfile : Profile
{
    public CategoriaProfile()
    {
        // Mapeo de CreateCategoriaDto → Categoria
        CreateMap<CreateCategoriaDto, Categoria>()
            .ForMember(dest => dest.IdCategoria, opt => opt.Ignore())
            .ForMember(dest => dest.EsActivo, opt => opt.MapFrom(src => true));

        // Mapeo de Categoria → CategoriaResponseDto
        CreateMap<Categoria, CategoriaResponseDto>();

        // Mapeo bidireccional
        CreateMap<CategoriaResponseDto, Categoria>();
    }
}
