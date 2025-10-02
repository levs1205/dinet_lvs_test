using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;

namespace Dinet.Orders.Application.Orders.Commands.DeleteOrder
{
    public record DeleteOrderCommand(int Id) : ICommand<Result>;
}