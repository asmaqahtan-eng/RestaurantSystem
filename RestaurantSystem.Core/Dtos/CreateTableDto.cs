namespace RestaurantSystem.Core.Dtos;

public class CreateTableDto
{
    // رقم الطاولة كما يراه الموظف (مثلاً: 1، 2، 3)
    public int TableNumber { get; set; }

    // عدد المقاعد
    public int Seats { get; set; }

    // حالة الطاولة: Available، Reserved، Occupied
    // قيمة افتراضية Available إذا لم يرسل المستخدم شيئاً
    public string Status { get; set; } = "Available";
}