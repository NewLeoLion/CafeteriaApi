using CafeteriaApi.Domain.Entities;
using CafeteriaApi.Infra.Data;
using CafeteriaApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaApi.Services;

public class CafeService : ICafeService
{
    private readonly CafeteriaDbContext _db;

    public CafeService(CafeteriaDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Cafe>> ListAsync(string? search = null)
    {
        var q = _db.Cafes.Include(c => c.Tamanhos).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(c => c.Nome.Contains(search));
        return await q.ToListAsync();
    }

    public async Task<Cafe?> GetByIdAsync(int id)
    {
        return await _db.Cafes.Include(c => c.Tamanhos).FirstOrDefaultAsync(c => c.Id == id);
    }
}
