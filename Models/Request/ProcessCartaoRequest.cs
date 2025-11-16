namespace CafeteriaApi.Models.Request;

public record ProcessCartaoRequest(
    int PedidoId,
    decimal Valor,
    string NumeroCartao,
    string NomeTitular,
    string Bandeira,
    string Ultimos4Digitos
);
