namespace CafeteriaApi.Domain.Entities;

public class ItemPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public virtual Pedido Pedido { get; set; } = null!;

    public int CafeId { get; set; }
    public virtual Cafe Cafe { get; set; } = null!;

    public int? TamanhoCafeId { get; set; }
    public virtual TamanhoCafe? TamanhoCafe { get; set; }

    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal => Quantidade * PrecoUnitario;
}
