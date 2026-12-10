namespace RestaurantSystem.Core.Models;

public class UserRole
{
    // المفتاح الأجنبي للمستخدم
    public int UserId { get; set; }

    // خاصية التنقل للوصول إلى المستخدم
    public User User { get; set; } = null!;

    // المفتاح الأجنبي للدور
    public int RoleId { get; set; }

    // خاصية التنقل للوصول إلى الدور
    public Role Role { get; set; } = null!;
}