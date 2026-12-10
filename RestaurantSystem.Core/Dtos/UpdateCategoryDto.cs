using System.ComponentModel.DataAnnotations;

namespace RestaurantSystem.Core.Dtos;

public class UpdateCategoryDto
{
    [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }
}