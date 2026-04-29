using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs.Productos;

namespace ECommerce.Application.Mappings;

/// <summary>
/// AutoMapper profile para mapear entre Producto y sus DTOs
/// </summary>
public class ProductoProfile : Profile
{
    public ProductoProfile()
    {
        // Mapeo de CreateProductoDto → Producto
        CreateMap<CreateProductoDto, Producto>()
            .ForMember(dest => dest.IdProducto, opt => opt.Ignore())
            .ForMember(dest => dest.FeCreacion, opt => opt.Ignore())
            .ForMember(dest => dest.EsActivo, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.Categoria, opt => opt.Ignore());

        // Mapeo de UpdateProductoDto → Producto
        CreateMap<UpdateProductoDto, Producto>()
            .ForMember(dest => dest.IdProducto, opt => opt.Ignore())
            .ForMember(dest => dest.FeCreacion, opt => opt.Ignore())
            .ForMember(dest => dest.Categoria, opt => opt.Ignore());

        // Mapeo de Producto → ProductoResponseDto
        CreateMap<Producto, ProductoResponseDto>()
            .ForMember(dest => dest.NombreCategoria, opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nombre : ""));

        // Mapeo bidireccional
        CreateMap<ProductoResponseDto, Producto>();
    }
}
