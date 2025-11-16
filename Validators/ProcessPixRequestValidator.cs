using CafeteriaApi.Models.Request;
using FluentValidation;

namespace CafeteriaApi.Validators;

public class ProcessPixRequestValidator : AbstractValidator<ProcessPixRequest>
{
    public ProcessPixRequestValidator()
    {
        RuleFor(x => x.PedidoId).GreaterThan(0);
        RuleFor(x => x.Valor).GreaterThan(0);
        RuleFor(x => x.ChavePix).NotEmpty();
    }
}
