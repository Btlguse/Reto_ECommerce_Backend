using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs.Ordenes;

namespace ECommerce.Application.Mappings;

/// <summary>
/// AutoMapper profile para mapear entre Orden y sus DTOs
/// </summary>
public class OrdenProfile : Profile
{
    public OrdenProfile()
    {
        // Mapeo de CreateOrdenDto
        CreateMap<CreateOrdenDto, Orden>()
            .ForMember(dest => dest.IdOrden, opt => opt.Ignore())
            .ForMember(dest => dest.CodigoOrden, opt => opt.Ignore())
            .ForMember(dest => dest.IdCliente, opt => opt.Ignore())
            .ForMember(dest => dest.Total, opt => opt.Ignore())
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => "PENDIENTE"))
            .ForMember(dest => dest.FeOrden, opt => opt.Ignore());

        // Mapeo de Orden → OrdenResponseDto
        CreateMap<Orden, OrdenResponseDto>()
            .ForMember(dest => dest.Detalles, opt => opt.MapFrom(src => src.OrdenDetalles));

        // Mapeo de OrdenDetalle → OrdenDetalleResponseDto
        CreateMap<OrdenDetalle, OrdenDetalleResponseDto>()
            .ForMember(dest => dest.NombreProducto, opt => opt.MapFrom(src => src.Producto != null ? src.Producto.Nombre : ""));

        // Mapeo bidireccional
        CreateMap<OrdenResponseDto, Orden>();
    }
}
