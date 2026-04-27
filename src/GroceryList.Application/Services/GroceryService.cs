using GroceryList.Domain.Entities;
using GroceryList.Domain.Repositories;

namespace GroceryList.Application.Services;

public sealed class GroceryService : IGroceryService
{
    private readonly IGroceryRepository _repository;

    public GroceryService(IGroceryRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<GroceryItem>> GetItemsAsync(CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<GroceryItem>> AddItemAsync(string name, int quantity, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name is required.", nameof(name));
        }

        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");
        }

        var normalizedName = name.Trim();
        var items = (await _repository.GetAllAsync(cancellationToken)).ToList();
        var existingItem = items.FirstOrDefault(i =>
            string.Equals(i.Name, normalizedName, StringComparison.OrdinalIgnoreCase));

        if (existingItem is not null)
        {
            existingItem.Increase(quantity);
        }
        else
        {
            items.Add(new GroceryItem(Guid.NewGuid(), normalizedName, quantity));
        }

        await _repository.SaveAllAsync(items, cancellationToken);
        return items;
    }

    public async Task<IReadOnlyList<GroceryItem>> IncreaseQuantityAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        var item = FindItemById(items, id);
        item.Increase();

        await _repository.SaveAllAsync(items, cancellationToken);
        return items;
    }

    public async Task<IReadOnlyList<GroceryItem>> DecreaseQuantityAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        var item = FindItemById(items, id);
        item.Decrease();

        await _repository.SaveAllAsync(items, cancellationToken);
        return items;
    }

    public async Task<IReadOnlyList<GroceryItem>> DeleteItemAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var items = (await _repository.GetAllAsync(cancellationToken)).ToList();
        var removedCount = items.RemoveAll(item => item.Id == id);

        if (removedCount == 0)
        {
            throw new InvalidOperationException("Item not found.");
        }

        await _repository.SaveAllAsync(items, cancellationToken);
        return items;
    }

    private static GroceryItem FindItemById(IReadOnlyList<GroceryItem> items, Guid id)
    {
        return items.FirstOrDefault(item => item.Id == id)
            ?? throw new InvalidOperationException("Item not found.");
    }
}
