using FluentValidation;
using SmartPark.Borders.Shared.Messages;

namespace SmartPark.Borders.Validators.Shared
{
    public class CpfValidator : AbstractValidator<string>
    {
        public CpfValidator()
        {
            RuleFor(cpf => cpf)
                .NotEmpty().WithMessage(ValidationMessages.CustomerCpfInvalid)
                .Must(BeValidCpf).WithMessage(ValidationMessages.CustomerCpfInvalid);
        }

        private bool BeValidCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            cpf = new string(cpf.Where(char.IsDigit).ToArray());

            if (cpf.Length != 11)
                return false;

            if (cpf.Distinct().Count() == 1)
                return false;

            var sum = 0;
            for (int i = 0; i < 9; i++)
                sum += (cpf[i] - '0') * (10 - i);

            var remainder = (sum * 10) % 11;
            if (remainder == 10 || remainder == 11)
                remainder = 0;

            if (remainder != (cpf[9] - '0'))
                return false;

            sum = 0;
            for (int i = 0; i < 10; i++)
                sum += (cpf[i] - '0') * (11 - i);

            remainder = (sum * 10) % 11;
            if (remainder == 10 || remainder == 11)
                remainder = 0;

            return remainder == (cpf[10] - '0');
        }
    }
}
