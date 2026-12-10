namespace RestaurantSystem.Core.Dtos;

public class PaymentQueryDto
{
    // البحث بطريقة الدفع (مثلاً: search=Cash)
    public string? Search { get; set; }

    // فلترة حسب رقم الطلب (مثلاً: orderId=2)
    public int? OrderId { get; set; }

    // فلترة حسب أقل مبلغ (مثلاً: minAmount=10)
    public decimal? MinAmount { get; set; }

    // فلترة حسب أعلى مبلغ (مثلاً: maxAmount=50)
    public decimal? MaxAmount { get; set; }

    // فلترة حسب تاريخ البداية (مثلاً: fromDate=2026-12-01)
    public DateTime? FromDate { get; set; }

    // فلترة حسب تاريخ النهاية (مثلاً: toDate=2026-12-31)
    public DateTime? ToDate { get; set; }

    // الترتيب: "amount" أو "paidat" (الافتراضي حسب وقت الدفع)
    public string? SortBy { get; set; }

    // true = تنازلي، false = تصاعدي (الافتراضي)
    public bool Descending { get; set; } = false;

    // رقم الصفحة (تبدأ من 1)
    public int Page { get; set; } = 1;

    // عدد العناصر في الصفحة
    public int PageSize { get; set; } = 10;
}