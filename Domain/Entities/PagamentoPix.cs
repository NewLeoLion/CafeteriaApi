namespace CafeteriaApi.Domain.Entities;

public class PagamentoPix : Pagamento
{
    public string ChavePix { get; set; } = string.Empty;
    public string CodigoTransacao { get; set; } = string.Empty;
}
