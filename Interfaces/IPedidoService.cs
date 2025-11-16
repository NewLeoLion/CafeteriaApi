using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Models.Request;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeteriaApi.Interfaces;

public interface IPedidoService
{
    Task<Pedido> CreateAsync(int clienteId, CreatePedidoRequest request);
    Task<IEnumerable<Pedido>> ListByClienteAsync(int clienteId);
    Task<Pedido?> GetByIdAsync(int id);
    Task<Pedido?> UpdateStatusAsync(int pedidoId, string novoStatus);
}
