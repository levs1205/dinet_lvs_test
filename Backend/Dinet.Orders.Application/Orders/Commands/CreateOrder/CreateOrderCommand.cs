using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Application.Orders.DTOs;

namespace Dinet.Orders.Application.Orders.Commands.CreateOrder
{
    public record CreateOrderCommand(CreateOrderDto OrderDto) : ICommand<Result<OrderDto>>;
}