using FluentValidation;
using Palco.Api.Events.Contracts;

namespace Palco.Api.Events.Validations;

public sealed class CreateTicketTypeValidator : AbstractValidator<CreateTicketTypeRequest>
{
    public CreateTicketTypeValidator()
    {
        RuleFor(t => t.Name)
            .NotEmpty()
            .WithMessage("Ticket type name is required.")
            .MaximumLength(100)
            .WithMessage("Ticket type name must not exceed 100 characters.");

        RuleFor(t => t.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Ticket type price must be greater than or equal to 0.");

        RuleFor(t => t.Currency)
            .NotEmpty()
            .WithMessage("Ticket type currency is required.")
            .Length(3)
            .WithMessage("Ticket type currency must be a 3-letter ISO code.");

        RuleFor(t => t.Quantity)
            .GreaterThan(0)
            .WithMessage("Ticket type quantity must be greater than 0.");
    }
}
