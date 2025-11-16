namespace CafeteriaApi.Models.Response;

public record ClienteResponse(
    int Id,
    string Nome,
    string Email,
    string Cpf,
    DateTime DataNascimento
);
