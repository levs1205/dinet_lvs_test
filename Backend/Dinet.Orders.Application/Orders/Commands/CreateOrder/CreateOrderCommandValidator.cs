using FluentValidation;
using Dinet.Orders.Application.Orders.DTOs;

namespace Dinet.Orders.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.OrderDto.Customer)
            .NotEmpty()
            .WithMessage("El cliente es requerido")
            .MaximumLength(100)
            .WithMessage("El cliente no puede exceder 100 caracteres");

        RuleFor(x => x.OrderDto.Date)
            .NotEmpty()
            .WithMessage("La fecha es requerida");

        RuleFor(x => x.OrderDto.Details)
            .NotEmpty()
            .WithMessage("Una orden debe tener al menos un detalle");

        RuleForEach(x => x.OrderDto.Details)
            .SetValidator(new CreateOrderDetailDtoValidator());
    }
}

public class CreateOrderDetailDtoValidator : AbstractValidator<CreateOrderDetailDto>
{
    public CreateOrderDetailDtoValidator()
    {
        RuleFor(x => x.Product)
            .NotEmpty()
            .WithMessage("El producto es requerido")
            .MaximumLength(100)
            .WithMessage("El producto no puede exceder 100 caracteres");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("La cantidad debe ser mayor a cero");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El precio unitario no puede ser negativo");
    }
}