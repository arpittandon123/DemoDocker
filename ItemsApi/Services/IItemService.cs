using ItemsApi.Models;

namespace ItemsApi.Services;

public interface IItemService
{
    IEnumerable<Item> GetItems();
}
