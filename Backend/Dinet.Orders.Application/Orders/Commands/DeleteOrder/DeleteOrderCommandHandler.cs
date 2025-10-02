using Dinet.Orders.Application.Common.Interfaces;
using Dinet.Orders.Application.Common.Models;
using Dinet.Orders.Domain.Interfaces;

namespace Dinet.Orders.Application.Orders.Commands.DeleteOrder;

public class DeleteOrderCommandHandler : ICommandHandler<DeleteOrderCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var exists = await _unitOfWork.Orders.ExistsAsync(request.Id);
            if (!exists)
            {
                return Result.Failure($"Orden con ID {request.Id} no encontrada");
            }

            await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.Orders.DeleteAsync(request.Id);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return Result.Success();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return Result.Failure($"Error interno: {ex.Message}");
        }
    }
}