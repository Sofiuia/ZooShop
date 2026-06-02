namespace ZooShop.Components.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsNew { get; set; }
    public bool IsPopular { get; set; }
    public string Description { get; set; } = string.Empty;
}
