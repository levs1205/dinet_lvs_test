using AutoMapper;
using Dinet.Orders.Application.Orders.DTOs;
using Dinet.Orders.Domain.Entities;

namespace Dinet.Orders.Application.Common.Mappings
{
    public class OrdenMappingProfile : Profile
    {
        public OrdenMappingProfile()
        {
            CreateMap<Order, OrderDto>();
            CreateMap<Order, OrderListDto>();
            CreateMap<OrderDetail, OrderDetailDto>();

            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Total, opt => opt.Ignore())
                .ForMember(dest => dest.Details, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<CreateOrderDetailDto, OrderDetail>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Subtotal, opt => opt.Ignore())
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.Order, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        }
    }
}