using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Infra.Data;
using CafeteriaApi.Interfaces;
using CafeteriaApi.Models.Request;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Services;

public class PagamentoService : IPagamentoService
{
    private readonly CafeteriaDbContext _db;

    public PagamentoService(CafeteriaDbContext db)
    {
        _db = db;
    }

    public async Task<Pagamento> ProcessPixAsync(ProcessPixRequest request)
    {
        var pagamento = new PagamentoPix
        {
            PedidoId = request.PedidoId,
            Valor = request.Valor,
            ChavePix = request.ChavePix,
            DataPagamento = DateTime.UtcNow
        };

        _db.Pagamentos.Add(pagamento);
        await _db.SaveChangesAsync();

        return pagamento;
    }

    public async Task<Pagamento> ProcessCartaoAsync(ProcessCartaoRequest request)
    {
        var pagamento = new PagamentoCartao
        {
            PedidoId = request.PedidoId,
            Valor = request.Valor,
            NumeroCartao = request.NumeroCartao,
            NomeTitular = request.NomeTitular,
            Bandeira = request.Bandeira,
            Ultimos4Digitos = request.Ultimos4Digitos,
            DataPagamento = DateTime.UtcNow
        };

        _db.Pagamentos.Add(pagamento);
        await _db.SaveChangesAsync();

        return pagamento;
    }

    public async Task<Pagamento?> GetByPedidoIdAsync(int pedidoId)
    {
        return await _db.Pagamentos.FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
    }

    public async Task<Pagamento?> ConfirmPixAsync(int pedidoId, string codigoTransacao)
    {
        var pagamento = await GetByPedidoIdAsync(pedidoId) as PagamentoPix;
        if (pagamento is null) return null;
        pagamento.CodigoTransacao = codigoTransacao;
        _db.Pagamentos.Update(pagamento);
        await _db.SaveChangesAsync();
        return pagamento;
    }
}
