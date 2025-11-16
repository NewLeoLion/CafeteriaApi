namespace CafeteriaApi.Models.Request;

public record UpdateClienteRequest(
 string Nome,
 string Email,
 string Cpf,
 DateTime DataNascimento
);
