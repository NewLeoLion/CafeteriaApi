using CafeteriaApi.Models.Request;
using System.Collections.Concurrent;

namespace CafeteriaApi.Services;

// Simple in-memory cart per client (not persisted)
public class CarrinhoService
{
    private static readonly ConcurrentDictionary<int, List<ItemCarrinho>> _carts = new();

    public Task AddItemAsync(int clienteId, AddCarrinhoRequest req)
    {
        var cart = _carts.GetOrAdd(clienteId, _ => new List<ItemCarrinho>());
        cart.Add(new ItemCarrinho { Id = (cart.Count > 0 ? cart.Max(i => i.Id) + 1 : 1), CafeId = req.CafeId, TamanhoCafeId = req.TamanhoCafeId, Quantidade = req.Quantidade, PrecoUnitario = req.PrecoUnitario });
        return Task.CompletedTask;
    }

    public Task<IEnumerable<ItemCarrinho>> GetCartAsync(int clienteId)
    {
        _carts.TryGetValue(clienteId, out var cart);
        return Task.FromResult((IEnumerable<ItemCarrinho>)(cart ?? new List<ItemCarrinho>()));
    }

    public Task RemoveItemAsync(int clienteId, int itemId)
    {
        if (_carts.TryGetValue(clienteId, out var cart))
        {
            var item = cart.FirstOrDefault(i => i.Id == itemId);
            if (item != null) cart.Remove(item);
        }
        return Task.CompletedTask;
    }

    public Task UpdateItemAsync(int clienteId, int itemId, int quantidade)
    {
        if (_carts.TryGetValue(clienteId, out var cart))
        {
            var item = cart.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                item.Quantidade = quantidade;
            }
        }
        return Task.CompletedTask;
    }

    public Task ClearCartAsync(int clienteId)
    {
        _carts.TryRemove(clienteId, out _);
        return Task.CompletedTask;
    }
}

public class ItemCarrinho
{
    public int Id { get; set; }
    public int CafeId { get; set; }
    public int? TamanhoCafeId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}
