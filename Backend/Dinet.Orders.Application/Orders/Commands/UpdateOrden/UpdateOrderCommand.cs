using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Application.Orders.DTOs;

namespace Dinet.Orders.Application.Orders.Commands.UpdateOrder
{ 
    public record UpdateOrderCommand(int Id, UpdateOrderDto OrderDto) : ICommand<Result<OrderDto>>;
}