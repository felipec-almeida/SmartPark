using FluentValidation;
using SmartPark.Borders.Dtos.ParkingRecord.Request;
using SmartPark.Borders.Shared.Messages;

namespace SmartPark.Borders.Validators.ParkingRecord
{
    public class PostParkingRecordRequestValidator : AbstractValidator<PostParkingRecordRequest>
    {
        public PostParkingRecordRequestValidator()
        {
            RuleFor(x => x.ParkingLotId)
                .NotNull()
                .WithMessage(ValidationMessages.ParkingLotIdRequired);

            RuleFor(x => x.Customer)
                .NotNull()
                .WithMessage(ValidationMessages.CustomerRequired)
                .SetValidator(new CustomerValidator());

            RuleFor(x => x.Vehicle)
                .NotNull()
                .WithMessage(ValidationMessages.VehicleRequired)
                .SetValidator(new VehicleValidator());

            RuleFor(x => x.EntryTime)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage(ValidationMessages.EntryTimeInvalid);

            RuleFor(x => x.RequestedHours)
                .GreaterThan(0)
                .WithMessage(ValidationMessages.RequestedHoursPositive);
        }
    }
}
