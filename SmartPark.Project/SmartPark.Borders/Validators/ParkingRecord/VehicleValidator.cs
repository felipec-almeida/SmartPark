using FluentValidation;
using SmartPark.Borders.Shared.Messages;
using SmartPark.Domain.Entities.ParkingRecord;

namespace SmartPark.Borders.Validators.ParkingRecord
{
    public class VehicleValidator : AbstractValidator<VehicleEntity>
    {
        public VehicleValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(ValidationMessages.VehicleNameRequired);

            RuleFor(x => x.Plate)
                .NotEmpty()
                .Matches("^[A-Z]{3}-?[0-9][A-Z0-9][0-9]{2}$")
                .WithMessage(ValidationMessages.VehiclePlateInvalid);

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage(ValidationMessages.VehicleTypeInvalid);
        }
    }
}
