using AutoMapper;
using ECommerce.Domain.Entities;
using ECommerce.Application.DTOs.Clientes;

namespace ECommerce.Application.Mappings;

/// <summary>
/// AutoMapper profile para mapear entre Cliente y sus DTOs
/// </summary>
public class ClienteProfile : Profile
{
    public ClienteProfile()
    {
        // Mapeo de CreateClienteDto → Cliente
        CreateMap<CreateClienteDto, Cliente>()
            .ForMember(dest => dest.IdCliente, opt => opt.Ignore())
            .ForMember(dest => dest.FeCreacion, opt => opt.Ignore())
            .ForMember(dest => dest.EsActivo, opt => opt.MapFrom(src => true));

        // Mapeo de UpdateClienteDto → Cliente
        CreateMap<UpdateClienteDto, Cliente>()
            .ForMember(dest => dest.IdCliente, opt => opt.Ignore())
            .ForMember(dest => dest.Correo, opt => opt.Ignore())
            .ForMember(dest => dest.Identificacion, opt => opt.Ignore())
            .ForMember(dest => dest.FeCreacion, opt => opt.Ignore())
            .ForMember(dest => dest.EsActivo, opt => opt.Ignore());

        // Mapeo de Cliente → ClienteResponseDto
        CreateMap<Cliente, ClienteResponseDto>();

        // Mapeo bidireccional
        CreateMap<ClienteResponseDto, Cliente>();
    }
}
