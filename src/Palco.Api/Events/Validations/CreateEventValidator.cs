using FluentValidation;
using Palco.Api.Events.Contracts;

namespace Palco.Api.Events.Validations;

public sealed class CreateEventValidator : AbstractValidator<CreateEventRequest>
{
    public CreateEventValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Event name is required.")
            .MaximumLength(200)
            .WithMessage("Event name must not exceed 200 characters.");

        RuleFor(x => x.StartDate)
            .LessThan(x => x.EndDate)
            .WithMessage("Start date must be before end date.");
        RuleFor(x => x.VenueCapacity)
            .GreaterThan(0)
            .WithMessage("Venue capacity must be greater than 0.");
    }
}
