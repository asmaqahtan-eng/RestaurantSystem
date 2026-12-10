namespace RestaurantSystem.Core.Models;

public class Payment
{
    public int Id { get; set; }

    // المبلغ المدفوع
    public decimal Amount { get; set; }

    // طريقة الدفع، مثل: Cash أو Card
    public string PaymentMethod { get; set; } = "Cash";

    // وقت الدفع
    public DateTime PaidAt { get; set; } = DateTime.Now;

    // المفتاح الأجنبي للطلب
    // نجعله فريداً (Unique) في قاعدة البيانات لضمان أن الطلب له دفعة واحدة فقط
    public int OrderId { get; set; }

    // خاصية التنقل للوصول إلى الطلب
    public Order Order { get; set; } = null!;
}