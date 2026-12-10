namespace RestaurantSystem.Core.Models;

public class OrderItem
{
    public int Id { get; set; }

    // الكمية المطلوبة من هذا الصنف
    public int Quantity { get; set; }

    // سعر الصنف وقت الطلب
    public decimal UnitPrice { get; set; }

    // المفتاح الأجنبي للطلب
    public int OrderId { get; set; }

    // خاصية التنقل للوصول إلى الطلب
    public Order Order { get; set; } = null!;

    // المفتاح الأجنبي للصنف
    public int MenuItemId { get; set; }

    // خاصية التنقل للوصول إلى الصنف
    public MenuItem MenuItem { get; set; } = null!;
}