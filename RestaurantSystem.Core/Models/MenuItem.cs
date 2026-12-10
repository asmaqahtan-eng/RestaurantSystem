namespace RestaurantSystem.Core.Models;

public class MenuItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Description { get; set; }

    // المفتاح الأجنبي (Foreign Key) الذي يربط الصنف بفئته
    public int CategoryId { get; set; }

    // خاصية التنقل (Navigation Property) للوصول إلى الفئة نفسها
    public Category Category { get; set; } = null!;

    // علاقة One-to-Many مع أصناف الطلبات
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}