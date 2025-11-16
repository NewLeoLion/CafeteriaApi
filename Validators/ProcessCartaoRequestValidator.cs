using CafeteriaApi.Models.Request;
using FluentValidation;

namespace CafeteriaApi.Validators;

public class ProcessCartaoRequestValidator : AbstractValidator<ProcessCartaoRequest>
{
    public ProcessCartaoRequestValidator()
    {
        RuleFor(x => x.PedidoId).GreaterThan(0);
        RuleFor(x => x.Valor).GreaterThan(0);
        RuleFor(x => x.NumeroCartao).NotEmpty().MinimumLength(12);
        RuleFor(x => x.NomeTitular).NotEmpty();
        RuleFor(x => x.Bandeira).NotEmpty();
        RuleFor(x => x.Ultimos4Digitos).NotEmpty().Length(4);
    }
}
