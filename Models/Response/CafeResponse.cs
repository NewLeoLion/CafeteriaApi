namespace CafeteriaApi.Models.Response;

public record TamanhoCafeResponse(
    int Id,
    string Tamanho,
    decimal PrecoAdicional
);

public record CafeResponse(
    int Id,
    string Nome,
    string Descricao,
    decimal PrecoBase,
    string ImagemUrl,
    IEnumerable<TamanhoCafeResponse> Tamanhos
);
