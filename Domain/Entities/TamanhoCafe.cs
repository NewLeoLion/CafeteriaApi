namespace CafeteriaApi.Domain.Entities;

public class TamanhoCafe
{
    public int Id { get; set; }
    public required string Tamanho { get; set; }
    public decimal PrecoAdicional { get; set; }

    public int CafeId { get; set; }
    public virtual Cafe Cafe { get; set; } = null!;
}
