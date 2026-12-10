namespace RestaurantSystem.Core.Dtos;

public class UpdateTableDto
{
    // رقم الطاولة الجديد (اختياري)
    public int? TableNumber { get; set; }

    // عدد المقاعد الجديد (اختياري)
    public int? Seats { get; set; }

    // الحالة الجديدة (اختياري)
    public string? Status { get; set; }
}