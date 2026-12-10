using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Core.Dtos;

public class UpdateMenuItemDto
{
    [StringLength(100, ErrorMessage = "Menu item name cannot exceed 100 characters.")]
    public string? Name { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0.")]
    public decimal? Price { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Category id must be a valid id.")]
    public int? CategoryId { get; set; }
}