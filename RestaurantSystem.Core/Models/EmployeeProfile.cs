namespace RestaurantSystem.Core.Models;

public class EmployeeProfile
{
    public int Id { get; set; }

    // رقم الجوال الخاص بالموظف
    public string PhoneNumber { get; set; } = string.Empty;

    // تاريخ تعيين الموظف
    public DateTime HireDate { get; set; }

    // المفتاح الأجنبي للمستخدم
    // نجعله فريداً (Unique) عند إعداد DbContext ليصبح العلاقة One-to-One فعلياً
    public int UserId { get; set; }

    // خاصية التنقل للوصول إلى حساب المستخدم
    public User User { get; set; } = null!;
}