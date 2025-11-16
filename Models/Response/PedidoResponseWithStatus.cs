namespace CafeteriaApi.Models.Response;

public record PedidoResponseWithStatus(
    int Id,
    int ClienteId,
    int EnderecoId,
    float ValorTotal,
    string StatusPedido,
    IEnumerable<ItemPedidoResponse> Itens
);
