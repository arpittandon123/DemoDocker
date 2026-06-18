using ItemsApi.Repositories;
using ItemsApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register repository and service for dependency injection
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IItemService, ItemService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
