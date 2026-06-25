using ItemsApi.Repositories;
using ItemsApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Configure EF Core with SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ItemsDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register repository and service for dependency injection
builder.Services.AddScoped<IItemRepository, ItemDBRepository>();
builder.Services.AddScoped<IItemService, ItemService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => "API running");

app.Run();