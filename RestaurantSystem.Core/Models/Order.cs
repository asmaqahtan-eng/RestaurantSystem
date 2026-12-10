namespace RestaurantSystem.Core.Models;

public class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    // حالة الطلب: New، Preparing، Ready، Paid
    public string Status { get; set; } = "New";

    // المفتاح الأجنبي للطاولة
    public int TableId { get; set; }

    // خاصية التنقل للوصول إلى الطاولة
    public Table Table { get; set; } = null!;

    // المفتاح الأجنبي للموظف الذي فتح الطلب
    public int UserId { get; set; }

    // خاصية التنقل للوصول إلى الموظف
    public User User { get; set; } = null!;

    // علاقة One-to-Many مع أصناف الطلب
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // علاقة One-to-One مع الدفعة (الطلب له دفعة واحدة)
    public Payment? Payment { get; set; }
}