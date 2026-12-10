using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface IOrderRepository
{
    // ترجع كل الطلبات (بدون تقسيم صفحات)
    Task<IEnumerable<Order>> GetAllAsync();

    // ترجع صفحة واحدة من الطلبات مع البحث والفلترة والترتيب
    Task<PagedResult<Order>> GetPagedAsync(OrderQueryDto query);

    // ترجع طلباً واحداً بالرقم (مع عناصره وأصنافه)، أو null إذا لم يوجد
    Task<Order?> GetByIdAsync(int id);

    // تضيف طلباً جديداً وتحفظه في قاعدة البيانات
    Task<Order> AddAsync(Order order);

    // تحدّث طلباً موجوداً
    Task UpdateAsync(Order order);

    // تحذف طلباً
    Task DeleteAsync(Order order);

    // تتحقق هل الطلب موجود بهذا الرقم
    Task<bool> ExistsAsync(int id);
}