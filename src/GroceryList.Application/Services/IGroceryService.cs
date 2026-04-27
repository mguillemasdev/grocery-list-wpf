using GroceryList.Domain.Entities;

namespace GroceryList.Application.Services;

public interface IGroceryService
{
    Task<IReadOnlyList<GroceryItem>> GetItemsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GroceryItem>> AddItemAsync(string name, int quantity, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GroceryItem>> IncreaseQuantityAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GroceryItem>> DecreaseQuantityAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<GroceryItem>> DeleteItemAsync(Guid id, CancellationToken cancellationToken = default);
}
