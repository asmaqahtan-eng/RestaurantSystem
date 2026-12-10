namespace RestaurantSystem.Core.Models;

public class Reservation
{
    public int Id { get; set; }

    // موعد الحجز
    public DateTime ReservationTime { get; set; }

    // عدد الأشخاص المتوقعين
    public int GuestCount { get; set; }

    // المفتاح الأجنبي للزبون
    public int CustomerId { get; set; }

    // خاصية التنقل للوصول إلى بيانات الزبون
    public Customer Customer { get; set; } = null!;

    // المفتاح الأجنبي للطاولة
    public int TableId { get; set; }

    // خاصية التنقل للوصول إلى بيانات الطاولة
    public Table Table { get; set; } = null!;
}
