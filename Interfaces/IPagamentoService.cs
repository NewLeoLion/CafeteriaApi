using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Models.Request;

namespace CafeteriaApi.Interfaces;

public interface IPagamentoService
{
    Task<Pagamento> ProcessPixAsync(ProcessPixRequest request);
    Task<Pagamento> ProcessCartaoAsync(ProcessCartaoRequest request);
    Task<Pagamento?> GetByPedidoIdAsync(int pedidoId);
    Task<Pagamento?> ConfirmPixAsync(int pedidoId, string codigoTransacao);
}
