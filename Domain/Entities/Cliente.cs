namespace CafeteriaApi.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public DateTime DataNascimento { get; set; }
    public string Email { get; set; }
    public string Cpf { get; set; }

    public virtual ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();
    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
