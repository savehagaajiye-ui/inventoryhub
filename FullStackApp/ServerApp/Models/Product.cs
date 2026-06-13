namespace ServerApp.Models;

/// <summary>
/// Standardized product model for InventoryHub API responses (Activity 3).
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Price { get; set; }
    public int Stock { get; set; }
    public Category Category { get; set; } = new();
}
