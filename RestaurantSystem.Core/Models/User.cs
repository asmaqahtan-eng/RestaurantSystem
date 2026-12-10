namespace RestaurantSystem.Core.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // كلمة المرور المشفرة، وليست كلمة المرور الأصلية
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // علاقة Many-to-Many مع الأدوار عبر جدول UserRoles
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    // علاقة One-to-One مع ملف الموظف
    public EmployeeProfile? EmployeeProfile { get; set; }

    // علاقة One-to-Many مع الطلبات التي فتحها الموظف
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}