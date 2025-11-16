using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Infra.Data;
using CafeteriaApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Services;

public class EntregaService : IEntregaService
{
    private readonly CafeteriaDbContext _db;

    public EntregaService(CafeteriaDbContext db)
    {
        _db = db;
    }

    public async Task<Entrega> UpdateStatusAsync(int pedidoId, string status)
    {
        var entrega = await _db.Set<Entrega>().FirstOrDefaultAsync(e => e.PedidoId == pedidoId);
        if (entrega is null)
        {
            entrega = new Entrega { PedidoId = pedidoId, Status = status, DataAtualizacao = DateTime.UtcNow };
            _db.Set<Entrega>().Add(entrega);
        }
        else
        {
            entrega.Status = status;
            entrega.DataAtualizacao = DateTime.UtcNow;
            _db.Set<Entrega>().Update(entrega);
        }

        await _db.SaveChangesAsync();
        return entrega;
    }

    public async Task<Entrega?> GetByPedidoIdAsync(int pedidoId)
    {
        return await _db.Set<Entrega>().FirstOrDefaultAsync(e => e.PedidoId == pedidoId);
    }
}
