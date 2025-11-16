namespace CafeteriaApi.Domain.Entities;

public abstract class Pagamento
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataPagamento { get; set; } = DateTime.Now;
    public int PedidoId { get; set; }
    public virtual Pedido Pedido { get; set; } = null!;
}
