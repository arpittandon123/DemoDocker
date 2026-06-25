using ItemsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ItemsApi.Repositories;

public class ItemsDbContext : DbContext
{
    public ItemsDbContext(DbContextOptions<ItemsDbContext> options) : base(options)
    {
    }

    public DbSet<Item> Items { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map Items DbSet to 'items' table in the database
        modelBuilder.Entity<Item>().ToTable("Items");
    }
}