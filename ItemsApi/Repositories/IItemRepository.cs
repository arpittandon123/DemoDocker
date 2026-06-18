using ItemsApi.Models;

namespace ItemsApi.Repositories;

public interface IItemRepository
{
    IEnumerable<Item> GetAll();
}
