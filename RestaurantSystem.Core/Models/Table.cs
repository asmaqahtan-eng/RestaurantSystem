namespace RestaurantSystem.Core.Models;

public class Table
{
    public int Id { get; set; }

    // رقم الطاولة كما يراه الموظف (مثلاً: 1، 2، 3)
    public int TableNumber { get; set; }

    public int Seats { get; set; }

    // حالة الطاولة: Available، Reserved، Occupied
    public string Status { get; set; } = "Available";

    // علاقة One-to-Many مع الحجوزات
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    // علاقة One-to-Many مع الطلبات
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}