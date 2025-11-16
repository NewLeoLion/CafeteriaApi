namespace CafeteriaApi.Models.Response;

public record PagamentoResponse(
    int Id,
    decimal Valor,
    DateTime DataPagamento,
    int PedidoId,
    string Tipo,
    string? Detalhes
);
