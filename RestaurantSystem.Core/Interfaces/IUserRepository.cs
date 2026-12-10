using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface IUserRepository
{
    // البحث عن مستخدم باسم المستخدم مع أدواره
    Task<User?> GetByUsernameAsync(string username);

    // التحقق هل اسم المستخدم مستخدم من قبل
    Task<bool> UsernameExistsAsync(string username);

    // التحقق هل البريد مستخدم من قبل
    Task<bool> EmailExistsAsync(string email);

    // إضافة مستخدم جديد وحفظه في قاعدة البيانات
    Task AddAsync(User user);

    // جلب الدور بالاسم (مثل Employee) لربطه بالمستخدم الجديد
    Task<Role?> GetRoleByNameAsync(string roleName);

    // حفظ التغييرات (يُستدعى بعد الإضافة)
    Task SaveChangesAsync();
}
