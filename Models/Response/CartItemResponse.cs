namespace CafeteriaApi.Models.Response;

public record CartItemResponse(
    int Id,
    int CafeId,
    int? TamanhoCafeId,
    int Quantidade,
    decimal PrecoUnitario
);
