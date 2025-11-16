namespace CafeteriaApi.Models.Request;

public record CreateEnderecoRequest(
 string Rua,
 string Numero,
 string Bairro,
 string Cidade,
 string Estado,
 string Cep
);
