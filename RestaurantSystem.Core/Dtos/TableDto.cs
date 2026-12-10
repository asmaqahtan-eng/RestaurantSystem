namespace RestaurantSystem.Core.Dtos;

public class TableDto
{
    // رقم تعريف الطاولة في قاعدة البيانات
    public int Id { get; set; }

    // رقم الطاولة كما يراه الموظف (مثلاً: 1، 2، 3)
    public int TableNumber { get; set; }

    // عدد المقاعد
    public int Seats { get; set; }

    // حالة الطاولة: Available، Reserved، Occupied
    public string Status { get; set; } = string.Empty;
}