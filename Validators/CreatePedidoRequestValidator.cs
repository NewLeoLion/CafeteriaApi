using CafeteriaApi.Models.Request;
using FluentValidation;

namespace CafeteriaApi.Validators;

public class CreatePedidoRequestValidator : AbstractValidator<CreatePedidoRequest>
{
    public CreatePedidoRequestValidator()
    {
        RuleFor(x => x.EnderecoId).GreaterThan(0);
        RuleFor(x => x.Itens).NotEmpty().WithMessage("Pedido precisa conter ao menos um item");
        RuleForEach(x => x.Itens).SetValidator(new ItemPedidoRequestValidator());
    }
}

public class ItemPedidoRequestValidator : AbstractValidator<ItemPedidoRequest>
{
    public ItemPedidoRequestValidator()
    {
        RuleFor(x => x.CafeId).GreaterThan(0);
        RuleFor(x => x.Quantidade).GreaterThan(0);
        RuleFor(x => x.PrecoUnitario).GreaterThan(0);
    }
}
