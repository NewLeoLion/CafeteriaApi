namespace CafeteriaApi.Models.Request;

public record ItemPedidoRequest(
    int CafeId,
    int? TamanhoCafeId,
    int Quantidade,
    decimal PrecoUnitario
);

public record CreatePedidoRequest(
    int EnderecoId,
    List<ItemPedidoRequest> Itens
);
