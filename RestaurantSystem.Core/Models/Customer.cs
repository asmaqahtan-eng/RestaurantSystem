namespace RestaurantSystem.Core.Models;

public class Customer
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    // علاقة One-to-Many: الزبون يمكن أن يملك عدة حجوزات
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
