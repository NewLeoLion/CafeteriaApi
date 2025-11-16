namespace CafeteriaApi.Models.Request;

public record AddCarrinhoRequest(int CafeId, int? TamanhoCafeId, int Quantidade, decimal PrecoUnitario);
