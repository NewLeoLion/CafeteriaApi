namespace CafeteriaApi.Models.Response;

public record EntregaResponse(
    int Id,
    int PedidoId,
    string Status,
    DateTime DataAtualizacao
);
