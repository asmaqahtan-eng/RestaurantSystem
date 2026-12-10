namespace RestaurantSystem.Core.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    // علاقة One-to-Many: الفئة لها عدة أصناف
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}