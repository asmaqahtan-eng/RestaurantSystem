namespace RestaurantSystem.Core.Dtos;

public class TableQueryDto
{
    // البحث برقم الطاولة (مثلاً: tableNumber=2)
    public int? TableNumber { get; set; }

    // فلترة حسب الحالة: Available أو Reserved أو Occupied
    public string? Status { get; set; }

    // فلترة حسب أقل عدد مقاعد (مثلاً: minSeats=4)
    public int? MinSeats { get; set; }

    // فلترة حسب أعلى عدد مقاعد (مثلاً: maxSeats=6)
    public int? MaxSeats { get; set; }

    // الترتيب: "tablenumber" أو "seats" (الافتراضي حسب رقم الطاولة)
    public string? SortBy { get; set; }

    // true = تنازلي، false = تصاعدي (الافتراضي)
    public bool Descending { get; set; } = false;

    // رقم الصفحة (تبدأ من 1)
    public int Page { get; set; } = 1;

    // عدد العناصر في الصفحة
    public int PageSize { get; set; } = 10;
}