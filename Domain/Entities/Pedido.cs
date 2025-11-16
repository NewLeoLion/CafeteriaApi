namespace CafeteriaApi.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int EnderecoId { get; set; }
    public float ValorTotal { get; set; }
    public int StatusPedidoId { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;
    public virtual Endereco Endereco { get; set; } = null!;
    public virtual StatusPedido StatusPedido { get; set; } = null!;
    public virtual ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    public virtual Pagamento? Pagamento { get; set; }

    public bool PedidoEValido()
    {
        return Itens != null && Itens.Count > 0 && ValorTotal > 0;
    }
}
