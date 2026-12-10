namespace RestaurantSystem.Core.Dtos;

// البيانات التي يمكن تعديلها، وكل حقل اختياري (null يعني عدم التغيير)
public class UpdateCustomerDto
{
    public string? FullName { get; set; }

    public string? PhoneNumber { get; set; }
}