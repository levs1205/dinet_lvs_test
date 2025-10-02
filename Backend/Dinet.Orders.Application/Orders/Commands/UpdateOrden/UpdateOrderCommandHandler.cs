using AutoMapper;
using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Application.Orders.DTOs;
using Dinet.Orders.Domain.Entities;
using Dinet.Orders.Domain.Exceptions;
using Dinet.Orders.Domain.Interfaces;

namespace Dinet.Orders.Application.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommandHandler : ICommandHandler<UpdateOrderCommand, Result<OrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateOrderCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<OrderDto>> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Buscar la orden existente
                var order = await _unitOfWork.Orders.GetByIdAsync(request.Id);
                if (order == null)
                {
                    return Result<OrderDto>.Failure($"Orden con ID {request.Id} no encontrada");
                }

                // Verificar regla de negocio si cambió cliente o fecha
                if (order.Customer != request.OrderDto.Customer || order.Date.Date != request.OrderDto.Date.Date)
                {
                    var ordersExists = await _unitOfWork.Orders.GetByCustomerAndDateAsync(
                        request.OrderDto.Customer,
                        request.OrderDto.Date);

                    var orderInSameDate = ordersExists.Any(o => o.Id != request.Id);
                    if (orderInSameDate)
                    {
                        return Result<OrderDto>.Failure(
                            $"Ya existe una orden para el cliente {request.OrderDto.Customer} en la fecha {request.OrderDto.Date:yyyy-MM-dd}");
                    }
                }


                await _unitOfWork.BeginTransactionAsync();

                order.UpdateCustomerAndDate(request.OrderDto.Customer, request.OrderDto.Date);

                var actualdetails = order.Details.ToList();
                foreach (var detail in actualdetails)
                {
                    order.RemoveDetail(detail.Id);
                }

                foreach (var detailDto in request.OrderDto.Details)
                {
                    order.AddDetail(detailDto.Product, detailDto.Quantity, detailDto.UnitPrice);
                }

                order.ValidateOrderHasDetails();

                var orderUpdated = await _unitOfWork.Orders.UpdateAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                var orderDto = _mapper.Map<OrderDto>(orderUpdated);
                return Result<OrderDto>.Success(orderDto);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result<OrderDto>.Failure($"Error interno: {ex.Message}");
            }
        }
    }
}