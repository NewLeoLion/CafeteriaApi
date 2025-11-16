namespace CafeteriaApi.Domain.Entities;

public class Cafe
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal PrecoBase { get; set; }
    public string ImagemUrl { get; set; } = string.Empty;

    public virtual ICollection<TamanhoCafe> Tamanhos { get; set; } = new List<TamanhoCafe>();
}
