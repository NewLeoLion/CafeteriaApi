using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Infra.Data;
using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Services;

public class PedidoService : IPedidoService
{
    private readonly CafeteriaDbContext _db;

    public PedidoService(CafeteriaDbContext db)
    {
        _db = db;
    }

    public async Task<Pedido> CreateAsync(int clienteId, CreatePedidoRequest request)
    {
        var pedido = new Pedido
        {
            ClienteId = clienteId,
            EnderecoId = request.EnderecoId,
            ValorTotal = 0,
            StatusPedidoId = 1 // Default: AGUARDANDO_PAGAMENTO
        };

        foreach (var item in request.Itens)
        {
            var ip = new ItemPedido
            {
                CafeId = item.CafeId,
                TamanhoCafeId = item.TamanhoCafeId,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario
            };

            pedido.Itens.Add(ip);
            pedido.ValorTotal += (float)(ip.PrecoUnitario * ip.Quantidade);
        }

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        return pedido;
    }

    public async Task<IEnumerable<Pedido>> ListByClienteAsync(int clienteId)
    {
        return await _db.Pedidos
            .Include(p => p.StatusPedido)
            .Include(p => p.Itens)
            .Where(p => p.ClienteId == clienteId)
            .ToListAsync();
    }

    public async Task<Pedido?> GetByIdAsync(int id)
    {
        return await _db.Pedidos
            .Include(p => p.StatusPedido)
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Pedido?> UpdateStatusAsync(int pedidoId, string novoStatus)
    {
        var pedido = await GetByIdAsync(pedidoId);
        if (pedido is null) 
            return null;

        var statusPedido = await _db.StatusPedidos.FirstOrDefaultAsync(s => s.Nome == novoStatus);
        if (statusPedido is null)
            return null;

        pedido.StatusPedidoId = statusPedido.Id;
        _db.Pedidos.Update(pedido);
        await _db.SaveChangesAsync();

        return pedido;
    }
}
