namespace CafeteriaApi.Domain.Entities;

public class PagamentoCartao : Pagamento
{
    public string NumeroCartao { get; set; } = string.Empty;
    public string NomeTitular { get; set; } = string.Empty;
    public string Bandeira { get; set; } = string.Empty;
    public string Ultimos4Digitos { get; set; } = string.Empty;
}
