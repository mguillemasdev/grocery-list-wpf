using GroceryList.Domain.Entities;

namespace GroceryList.Domain.Repositories;

public interface IGroceryRepository
{
    Task<IReadOnlyList<GroceryItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SaveAllAsync(IReadOnlyCollection<GroceryItem> items, CancellationToken cancellationToken = default);
}
