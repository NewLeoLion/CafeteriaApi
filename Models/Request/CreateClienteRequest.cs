namespace CafeteriaApi.Models.Request;

public record CreateClienteRequest(
    string Nome,
    string Email,
    string Cpf,
    DateTime DataNascimento,
    string Password
);
