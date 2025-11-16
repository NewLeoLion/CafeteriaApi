namespace CafeteriaApi.Models.Request;

public record ProcessPixRequest(
    int PedidoId,
    decimal Valor,
    string ChavePix
);
