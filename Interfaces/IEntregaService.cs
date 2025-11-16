using CafeteriaApi.Domain.Entities;

namespace CafeteriaApi.Interfaces;

public interface IEntregaService
{
    Task<Entrega> UpdateStatusAsync(int pedidoId, string status);
    Task<Entrega?> GetByPedidoIdAsync(int pedidoId);
}
