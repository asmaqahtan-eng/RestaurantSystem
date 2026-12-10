namespace RestaurantSystem.Core.Dtos;

public class ReservationQueryDto
{
    // البحث باسم الزبون
    public string? Search { get; set; }

    // فلترة حسب الطاولة
    public int? TableId { get; set; }

    // فلترة حسب تاريخ الحجز (من وإلى)
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    // الترتيب: "time" أو "tablenumber"
    public string? SortBy { get; set; }

    public bool Descending { get; set; } = false;

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}