using Microsoft.EntityFrameworkCore;
using FurnitureStore.Web.Data;
using FurnitureStore.Web.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseSqlite("Data Source=furniture.db"));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.AddRazorPages();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
    DbInitializer.Initialize(context);
}

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

app.MapGet("/api/products", async (ApplicationContext db) =>
{
    var products = await db.FurnitureItems.ToListAsync();
    return Results.Ok(products);
});

app.MapPost("/api/orders", async (ApplicationContext db, HttpRequest req) =>
{
    try
    {
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        using var reader = new StreamReader(req.Body);
        var body = await reader.ReadToEndAsync();
        var data = JsonSerializer.Deserialize<OrderRequest>(body, options);

        if (data == null || string.IsNullOrWhiteSpace(data.FullName))
            return Results.BadRequest(new { error = "Неверные данные заказа" });

        var order = new Order
        {
            FullName = data.FullName,
            Phone = data.Phone,
            Address = data.Address,
            CreatedAt = DateTime.UtcNow,
            TotalPrice = data.Items.Sum(i => i.Price * i.Quantity),
            Items = data.Items.Select(i => new OrderItem
            {
                FurnitureItemId = i.ProductId,
                ProductName = i.ProductName,
                Price = i.Price,
                Quantity = i.Quantity
            }).ToList()
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        return Results.Ok(new { id = order.Id, status = "success", message = "Заказ оформлен!" });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();

record OrderRequest(string FullName, string Phone, string Address, List<OrderItemRequest> Items);
record OrderItemRequest(int ProductId, string ProductName, decimal Price, int Quantity);
