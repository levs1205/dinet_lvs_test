using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Application.Orders.DTOs;

namespace Dinet.Orders.Application.Orders.Queries.GetOrdersPaged
{
    public record GetOrdersPagedQuery(
        int PageNumber = 1,
        int PageSize = 10,
        string? Cliente = null,
        DateTime? FechaInicio = null,
        DateTime? FechaFin = null
    ) : IQuery<Result<PagedResult<OrderListDto>>>;
}