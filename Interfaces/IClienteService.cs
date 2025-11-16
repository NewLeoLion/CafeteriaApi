using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Models.Request;

namespace CafeteriaApi.Interfaces;

public interface IClienteService
{
    Task<Cliente> CreateAsync(CreateClienteRequest request);
    Task<Cliente?> GetByIdAsync(int id);
    Task<IEnumerable<Cliente>> ListAsync();

    Task<Cliente> UpdateAsync(int id, UpdateClienteRequest request);
    Task<Endereco> AddEnderecoAsync(int clienteId, CreateEnderecoRequest request);
    Task<IEnumerable<Endereco>> ListEnderecosAsync(int clienteId);
}
