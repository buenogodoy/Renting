using System;
using Renting.Application.UseCases.CreateVehicle;

namespace Renting.Api.Validation;

/// <summary>
/// Validates the data required to create a vehicle.
/// </summary>
public sealed class CreateVehicleValidator : AbstractValidator<CreateVehicleRequest>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateVehicleValidator"/> class.
    /// </summary>
    public CreateVehicleValidator()
    {
        RuleFor(x => x.Vin).NotEmpty();
        RuleFor(x => x.Make).NotEmpty();
        RuleFor(x => x.Model).NotEmpty();
        RuleFor(x => x.ManufacturedAt)
            .Must(d => d <= DateTime.UtcNow)
            .WithMessage("Fecha de fabricación inválida");
    }
}
