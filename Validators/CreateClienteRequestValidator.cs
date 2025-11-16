using CafeteriaApi.Models.Request;
using FluentValidation;

namespace CafeteriaApi.Validators;

public class CreateClienteRequestValidator : AbstractValidator<CreateClienteRequest>
{
    public CreateClienteRequestValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Cpf).NotEmpty().Length(11);
        RuleFor(x => x.DataNascimento).LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Data de nascimento inválida");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}
