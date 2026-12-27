using Application.Features.Customers.Commands;

namespace Application.Features.Customers.Validators
{
    internal class CreateCustomerCommandValidator
        : AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerCommandValidator()
        {
            RuleFor(c => c.CustomerName)
                .NotEmpty()
                .NotNull();

            RuleFor(c => c.PhoneNumber)
                .NotEmpty()
                .NotNull();
        }
    }
}
