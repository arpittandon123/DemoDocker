using ItemsApi.Models;
using ItemsApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ItemsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Item>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Item>> GetItems()
    {
        var items = _itemService.GetItems();
        return Ok(items);
    }
}
