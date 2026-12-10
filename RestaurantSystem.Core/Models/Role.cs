namespace RestaurantSystem.Core.Models;

public class Role
{
    public int Id { get; set; }

    // اسم الدور، مثل: Admin، Manager، Cashier، Chef، Employee
    public string Name { get; set; } = string.Empty;

    // علاقة Many-to-Many مع المستخدمين عبر جدول UserRoles
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}