namespace ServerApp.Models;

/// <summary>
/// Nested category object returned in each product JSON payload (Activity 3).
/// </summary>
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
