namespace RestaurantSystem.Core.Dtos;

public class OrderQueryDto
{
    // البحث في حالة الطلب (مثل New أو Paid)
    public string? Search { get; set; }

    // الترتيب: "orderdate" أو "tableid"
    public string? SortBy { get; set; }

    // true = تنازلي، false = تصاعدي (الافتراضي)
    public bool Descending { get; set; } = false;

    // فلترة حسب الحالة (مثل Paid)
    public string? Status { get; set; }

    // فلترة حسب رقم الطاولة
    public int? TableId { get; set; }

    // فلترة حسب تاريخ الطلب (من وإلى)
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    // رقم الصفحة (تبدأ من 1)
    public int Page { get; set; } = 1;

    // عدد العناصر في الصفحة
    public int PageSize { get; set; } = 10;
}