namespace RestaurantSystem.Core.Dtos;

public class CustomerQueryDto
{
    // البحث بالاسم أو رقم الهاتف
    public string? Search { get; set; }

    // الترتيب: "name" أو "reservations"
    public string? SortBy { get; set; }

    // true = تنازلي، false = تصاعدي (الافتراضي)
    public bool Descending { get; set; } = false;

    // رقم الصفحة (تبدأ من 1)
    public int Page { get; set; } = 1;

    // عدد العناصر في الصفحة
    public int PageSize { get; set; } = 10;
}