namespace CafeteriaApi.Models.Response;

public record EnderecoResponseDetailed(
 int Id,
 string Rua,
 string Numero,
 string Bairro,
 string Cidade,
 string Estado,
 string Cep,
 int ClienteId
);
