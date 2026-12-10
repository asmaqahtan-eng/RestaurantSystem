namespace RestaurantSystem.Core.Dtos;

public class MenuItemQueryDto
{
    // البحث بالاسم أو الوصف
    public string? Search { get; set; }

    // فلترة حسب الفئة (مثلاً: categoryId=3)
    public int? CategoryId { get; set; }

    // فلترة حسب أقل سعر (مثلاً: minPrice=10)
    public decimal? MinPrice { get; set; }

    // فلترة حسب أعلى سعر (مثلاً: maxPrice=25)
    public decimal? MaxPrice { get; set; }

    // الترتيب: "name" أو "price" (الافتراضي حسب الاسم)
    public string? SortBy { get; set; }

    // true = تنازلي، false = تصاعدي (الافتراضي)
    public bool Descending { get; set; } = false;

    // رقم الصفحة (تبدأ من 1)
    public int Page { get; set; } = 1;

    // عدد العناصر في الصفحة
    public int PageSize { get; set; } = 10;
}