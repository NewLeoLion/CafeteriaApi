namespace CafeteriaApi.Models.Response;

public record ItemPedidoResponse(
    int Id,
    int CafeId,
    int? TamanhoCafeId,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal
);
