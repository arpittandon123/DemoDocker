using ItemsApi.Models;
using ItemsApi.Repositories;

namespace ItemsApi.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<Item> GetItems() => _repository.GetAll();
}
