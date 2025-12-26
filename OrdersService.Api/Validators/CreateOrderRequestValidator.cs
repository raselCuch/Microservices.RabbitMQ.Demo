using FluentValidation;
using OrdersService.Api.DTOs;

namespace OrdersService.Api.Orders.Validators;

public class CreateOrderRequestValidator 
    : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Customer name is required")
            .MinimumLength(3).WithMessage("Customer name must have at least 3 characters");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("Total amount must be greater than 0");
    }
}
