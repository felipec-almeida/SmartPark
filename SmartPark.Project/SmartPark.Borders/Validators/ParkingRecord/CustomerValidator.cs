using FluentValidation;
using SmartPark.Borders.Shared.Messages;
using SmartPark.Borders.Validators.Shared;
using SmartPark.Domain.Entities.ParkingRecord;

namespace SmartPark.Borders.Validators.ParkingRecord
{
    public class CustomerValidator : AbstractValidator<CustomerEntity>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.CustomerNameRequired);

            RuleFor(x => x.Cpf)
                .SetValidator(new CpfValidator());
        }
    }
}
