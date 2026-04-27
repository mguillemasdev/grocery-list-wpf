namespace GroceryList.Domain.Entities;

public sealed class GroceryItem
{
    public GroceryItem(Guid id, string name, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Item name is required.", nameof(name));
        }

        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");
        }

        Id = id;
        Name = name.Trim();
        Quantity = quantity;
    }

    public Guid Id { get; }
    public string Name { get; }
    public int Quantity { get; private set; }

    public void Increase(int amount = 1)
    {
        if (amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        Quantity += amount;
    }

    public void Decrease(int amount = 1)
    {
        if (amount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        Quantity = Math.Max(1, Quantity - amount);
    }
}
