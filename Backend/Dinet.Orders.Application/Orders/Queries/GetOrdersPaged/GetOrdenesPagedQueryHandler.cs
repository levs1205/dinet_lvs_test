using AutoMapper;
using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Application.Orders.DTOs;
using Dinet.Orders.Domain.Interfaces;

namespace Dinet.Orders.Application.Orders.Queries.GetOrdersPaged;

public class GetOrdersPagedQueryHandler : IQueryHandler<GetOrdersPagedQuery, Result<PagedResult<OrderListDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetOrdersPagedQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<OrderListDto>>> Handle(GetOrdersPagedQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var (ordenes, totalCount) = await _unitOfWork.Orders.GetPagedWithoutDetailsAsync(
                request.PageNumber,
                request.PageSize,
                request.Cliente,
                request.FechaInicio,
                request.FechaFin);

            var ordersDto = _mapper.Map<IEnumerable<OrderListDto>>(ordenes);
            var pagedResult = new PagedResult<OrderListDto>(ordersDto, totalCount, request.PageNumber, request.PageSize);

            return Result<PagedResult<OrderListDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            return Result<PagedResult<OrderListDto>>.Failure($"Error interno: {ex.Message}");
        }
    }
}