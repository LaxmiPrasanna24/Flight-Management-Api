using FlightManagement.Api.DTOs;
using FluentValidation;

namespace FlightManagement.Api.Validators;

public class CreateFlightRequestValidator : AbstractValidator<CreateFlightRequest>
{
    public CreateFlightRequestValidator()
    {
        RuleFor(x => x.AirlineName).NotEmpty();
        RuleFor(x => x.FlightNumber).NotEmpty();
        RuleFor(x => x.FromCity).NotEmpty();
        RuleFor(x => x.ToCity).NotEmpty();

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.TotalSeats)
            .GreaterThan(0);

        RuleFor(x => x.AvailableSeats)
            .LessThanOrEqualTo(x => x.TotalSeats);

        RuleFor(x => x.ArrivalTime)
            .GreaterThan(x => x.DepartureTime)
            .WithMessage("Arrival time must be after departure time.");
    }
}