namespace RestaurantSystem.Core.Dtos;

// الزبون كما يُعرض في الرد
public class CustomerDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    // عدد الحجوزات للزبون (بدل إرسال كل الحجوزات)
    public int ReservationsCount { get; set; }
}