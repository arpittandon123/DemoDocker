using ItemsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ItemsApi.Repositories;

/// <summary>
/// Repository backed by SQL Server using EF Core.
/// Retrieves items from the Item table in the database.
/// </summary>
public class ItemDBRepository : IItemRepository
{
    private readonly ItemsDbContext _context;

    public ItemDBRepository(ItemsDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Item> GetAll() => _context.Items.AsNoTracking().ToList();
}