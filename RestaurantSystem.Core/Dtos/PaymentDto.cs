namespace RestaurantSystem.Core.Dtos;

public class PaymentDto
{
    // رقم الدفعة في قاعدة البيانات
    public int Id { get; set; }

    // المبلغ المدفوع
    public decimal Amount { get; set; }

    // طريقة الدفع: Cash أو Card
    public string PaymentMethod { get; set; } = string.Empty;

    // وقت الدفع
    public DateTime PaidAt { get; set; }

    // رقم الطلب المرتبط بالدفعة
    public int OrderId { get; set; }
}