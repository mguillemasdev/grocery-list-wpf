using System.Text.Json;
using GroceryList.Domain.Entities;
using GroceryList.Domain.Repositories;

namespace GroceryList.Infrastructure.Persistence;

public sealed class JsonGroceryRepository : IGroceryRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _storageFilePath;

    public JsonGroceryRepository(string storageFilePath)
    {
        _storageFilePath = storageFilePath;
    }

    public async Task<IReadOnlyList<GroceryItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_storageFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(_storageFilePath))
        {
            return new List<GroceryItem>();
        }

        await using var stream = File.OpenRead(_storageFilePath);
        var records = await JsonSerializer.DeserializeAsync<List<GroceryItemRecord>>(stream, SerializerOptions, cancellationToken)
            ?? new List<GroceryItemRecord>();

        return records.Select(record => new GroceryItem(record.Id, record.Name, record.Quantity)).ToList();
    }

    public async Task SaveAllAsync(IReadOnlyCollection<GroceryItem> items, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_storageFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var records = items
            .Select(item => new GroceryItemRecord(item.Id, item.Name, item.Quantity))
            .ToList();

        await using var stream = File.Create(_storageFilePath);
        await JsonSerializer.SerializeAsync(stream, records, SerializerOptions, cancellationToken);
    }

    private sealed record GroceryItemRecord(Guid Id, string Name, int Quantity);
}
