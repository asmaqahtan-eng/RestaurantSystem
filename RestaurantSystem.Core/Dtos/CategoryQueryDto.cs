namespace RestaurantSystem.Core.Dtos;

public class CategoryQueryDto
{
    // البحث بالاسم أو الوصف
    public string? Search { get; set; }

    // الترتيب: "name" أو "menuitems"
    public string? SortBy { get; set; }

    // true = تنازلي، false = تصاعدي (الافتراضي)
    public bool Descending { get; set; } = false;

    // الفلترة: true = فيها أصناف فقط، false = فارغة فقط، null = الكل
    public bool? HasMenuItems { get; set; }

    // رقم الصفحة (تبدأ من 1)
    public int Page { get; set; } = 1;

    // عدد العناصر في الصفحة
    public int PageSize { get; set; } = 10;
}
