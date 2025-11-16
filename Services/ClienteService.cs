using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Infra.Data;
using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Services;

public class ClienteService : IClienteService
{
    private readonly CafeteriaDbContext _db;

    public ClienteService(CafeteriaDbContext db)
    {
        _db = db;
    }

    public async Task<Cliente> CreateAsync(CreateClienteRequest request)
    {
        var cliente = new Cliente
        {
            Nome = request.Nome,
            Email = request.Email,
            Cpf = request.Cpf,
            DataNascimento = request.DataNascimento
        };

        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();

        return cliente;
    }

    public async Task<Cliente?> GetByIdAsync(int id)
    {
        return await _db.Clientes
            .Include(c => c.Enderecos)
            .Include(c => c.Pedidos)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Cliente>> ListAsync()
    {
        return await _db.Clientes.ToListAsync();
    }

    public async Task<Cliente> UpdateAsync(int id, UpdateClienteRequest request)
    {
        var cliente = await _db.Clientes.FindAsync(id) ?? throw new InvalidOperationException("Cliente não encontrado");
        cliente.Nome = request.Nome;
        cliente.Email = request.Email;
        cliente.Cpf = request.Cpf;
        cliente.DataNascimento = request.DataNascimento;
        _db.Clientes.Update(cliente);
        await _db.SaveChangesAsync();
        return cliente;
    }

    public async Task<Endereco> AddEnderecoAsync(int clienteId, CreateEnderecoRequest request)
    {
        var cliente = await _db.Clientes.FindAsync(clienteId) ?? throw new InvalidOperationException("Cliente não encontrado");
        var endereco = new Endereco
        {
            Rua = request.Rua,
            Numero = request.Numero,
            Bairro = request.Bairro,
            Cidade = request.Cidade,
            Estado = request.Estado,
            Cep = request.Cep,
            ClienteId = clienteId
        };
        _db.Enderecos.Add(endereco);
        await _db.SaveChangesAsync();
        return endereco;
    }

    public async Task<IEnumerable<Endereco>> ListEnderecosAsync(int clienteId)
    {
        return await _db.Enderecos.Where(e => e.ClienteId == clienteId).ToListAsync();
    }
}
