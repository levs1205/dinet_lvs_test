using AutoMapper;
using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Application.Orders.DTOs;
using Dinet.Orders.Domain.Entities;
using Dinet.Orders.Domain.Interfaces;

namespace Dinet.Orders.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, Result<OrderDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateOrderCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Verificar regla de negocio: no dos órdenes del mismo cliente en la misma fecha
            var ordersExistentes = await _unitOfWork.Orders.GetByCustomerAndDateAsync(
                request.OrderDto.Customer, 
                request.OrderDto.Date);

            if (ordersExistentes.Any())
            {
                return Result<OrderDto>.Failure(
                    $"Ya existe una orden para el cliente {request.OrderDto.Customer} en la fecha {request.OrderDto.Date:yyyy-MM-dd}");
            }

            // Crear la orden
            var order = new Order(request.OrderDto.Customer, request.OrderDto.Date);

            // Agregar detalles
            foreach (var detail in request.OrderDto.Details)
            {
                order.AddDetail(detail.Product, detail.Quantity, detail.UnitPrice);
            }

            // Validar que tiene detalles
            order.ValidateOrderHasDetails();

            // Guardar
            await _unitOfWork.BeginTransactionAsync();
            var orderCreated = await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            var orderDto = _mapper.Map<OrderDto>(orderCreated);
            return Result<OrderDto>.Success(orderDto);
        }
        catch (InvalidOperationException ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Result<OrderDto>.Failure(ex.Message);
        }
        catch (ArgumentException ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Result<OrderDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Result<OrderDto>.Failure($"Error interno: {ex.Message}");
        }
    }
}