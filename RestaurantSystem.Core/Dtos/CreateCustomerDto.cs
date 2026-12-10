namespace RestaurantSystem.Core.Dtos;

// البيانات المطلوبة لإنشاء زبون جديد
public class CreateCustomerDto
{
    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;
}