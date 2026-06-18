using ItemsApi.Models;

namespace ItemsApi.Repositories;

/// <summary>
/// In-memory repository backed by a static data store.
/// Replace the static list with actual DB calls (e.g. EF Core DbContext) when a database is available.
/// </summary>
public class ItemRepository : IItemRepository
{
    // Static in-memory data store — swap with DB context injection later.
    private static readonly List<Item> _items = new()
    {
        new Item { Id = 1, Name = "Laptop",     Description = "High-performance laptop",  Price = 1299.99m, Quantity = 10 },
        new Item { Id = 2, Name = "Mouse",      Description = "Wireless ergonomic mouse", Price = 49.99m,   Quantity = 50 },
        new Item { Id = 3, Name = "Keyboard",   Description = "Mechanical keyboard",      Price = 89.99m,   Quantity = 30 },
        new Item { Id = 4, Name = "Monitor",    Description = "4K UHD monitor",           Price = 599.99m,  Quantity = 15 },
        new Item { Id = 5, Name = "Headphones", Description = "Noise-cancelling headset", Price = 199.99m,  Quantity = 25 },
    };

    public IEnumerable<Item> GetAll() => _items;
}
