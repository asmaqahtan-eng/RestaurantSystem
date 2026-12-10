namespace RestaurantSystem.Core.Dtos;

public class ReservationDto
{
    public int Id { get; set; }

    public DateTime ReservationTime { get; set; }

    public int GuestCount { get; set; }

    public int CustomerId { get; set; }

    // اسم الزبون ورقم الطاولة للعرض بدل الأرقام فقط
    public string CustomerName { get; set; } = string.Empty;

    public int TableId { get; set; }

    public int TableNumber { get; set; }
}