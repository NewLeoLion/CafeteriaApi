namespace CafeteriaApi.Models.Response;

public record PedidoResponse(
    int Id,
    int ClienteId,
    int EnderecoId,
    float ValorTotal,
    IEnumerable<ItemPedidoResponse> Itens
);
