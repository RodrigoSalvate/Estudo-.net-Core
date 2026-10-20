using FluentValidation;
using Palco.Api.Events.Contracts;

namespace Palco.Api.Events.Validations;

public sealed class UpdateEventValidator : AbstractValidator<UpdateEventRequest>
{
    public UpdateEventValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Event name must not be empty.")
            .MaximumLength(200)
            .WithMessage("Event name must not exceed 200 characters.")
            .When(x => x.Name is not null);

        // PATCH semantics: the date range and the venue are value objects, replaced as a whole.
        RuleFor(x => x)
            .Must(x => x.StartDate.HasValue == x.EndDate.HasValue)
            .WithName("DateRange")
            .WithMessage("Start date and end date must be provided together.");

        RuleFor(x => x.StartDate)
            .LessThan(x => x.EndDate)
            .WithMessage("Start date must be before end date.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);

        RuleFor(x => x)
            .Must(x =>
                (x.VenueName, x.VenueAddress, x.VenueCapacity) is (null, null, null)
                    or (not null, not null, not null)
            )
            .WithName("Venue")
            .WithMessage("Venue name, address and capacity must be provided together.");

        RuleFor(x => x.VenueCapacity)
            .GreaterThan(0)
            .WithMessage("Venue capacity must be greater than 0.")
            .When(x => x.VenueCapacity.HasValue);
    }
}
