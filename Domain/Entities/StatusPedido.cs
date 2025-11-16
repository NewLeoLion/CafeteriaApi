namespace CafeteriaApi.Domain.Entities;

public class StatusPedido
{
    public int Id { get; set; }
    public required string Nome { get; set; } // AGUARDANDO_PAGAMENTO, EM_PREPARACAO, ENVIADO, CONCLUIDO
    public string? Descricao { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
