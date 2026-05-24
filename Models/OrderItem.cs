namespace FurnitureStore.Web.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int FurnitureItemId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Order? Order { get; set; }
    public FurnitureItem? FurnitureItem { get; set; }
}