namespace RestaurantSystem.Core.Dtos;

public class CreatePaymentDto
{
    // رقم الطلب الذي نريد دفع فاتورته
    public int OrderId { get; set; }

    // المبلغ المدفوع
    public decimal Amount { get; set; }

    // طريقة الدفع، والافتراضي Cash
    public string PaymentMethod { get; set; } = "Cash";
}
