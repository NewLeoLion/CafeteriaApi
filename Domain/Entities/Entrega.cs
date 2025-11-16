namespace CafeteriaApi.Domain.Entities;

public class Entrega
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public string Status { get; set; } = "Pendente"; // Pendente, EmRota, Entregue
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

    public virtual Pedido Pedido { get; set; } = null!;
}
