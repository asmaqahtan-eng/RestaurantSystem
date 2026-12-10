namespace RestaurantSystem.Core.Dtos;

public class MenuItemDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public int CategoryId { get; set; }
}