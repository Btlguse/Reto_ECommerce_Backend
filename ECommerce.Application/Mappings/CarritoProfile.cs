using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs.Carritos;

namespace ECommerce.Application.Mappings;

/// <summary>
/// AutoMapper profile para mapear entre Carrito y sus DTOs
/// </summary>
public class CarritoProfile : Profile
{
    public CarritoProfile()
    {
        // Mapeo de Carrito → CarritoResponseDto
        CreateMap<Carrito, CarritoResponseDto>()
            .ForMember(dest => dest.Detalles, opt => opt.MapFrom(src => src.CarritoDetalles))
            .ForMember(dest => dest.Total, opt => opt.MapFrom(src => 
                src.CarritoDetalles != null 
                    ? src.CarritoDetalles.Sum(cd => cd.Cantidad * cd.PrecioUnitario) 
                    : 0));

        // Mapeo de CarritoDetalle → CarritoDetalleResponseDto
        CreateMap<CarritoDetalle, CarritoDetalleResponseDto>()
            .ForMember(dest => dest.NombreProducto, opt => opt.MapFrom(src => src.Producto != null ? src.Producto.Nombre : ""));

        // Mapeo de AddToCarritoDto
        CreateMap<AddToCarritoDto, CarritoDetalle>()
            .ForMember(dest => dest.IdCarritoDetalle, opt => opt.Ignore())
            .ForMember(dest => dest.IdCarrito, opt => opt.Ignore())
            .ForMember(dest => dest.PrecioUnitario, opt => opt.Ignore())
            .ForMember(dest => dest.Carrito, opt => opt.Ignore())
            .ForMember(dest => dest.Producto, opt => opt.Ignore());
    }
}
