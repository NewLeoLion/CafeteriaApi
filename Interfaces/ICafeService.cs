using CafeteriaApi.Domain.Entities;

namespace CafeteriaApi.Interfaces;

public interface ICafeService
{
    Task<IEnumerable<Cafe>> ListAsync(string? search = null);
    Task<Cafe?> GetByIdAsync(int id);
}
