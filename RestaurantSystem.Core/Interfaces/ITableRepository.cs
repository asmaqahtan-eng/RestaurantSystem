using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface ITableRepository
{
    // جلب كل الطاولات
    Task<IEnumerable<Table>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة من الطاولات مع الفلترة والترتيب
    Task<PagedResult<Table>> GetPagedAsync(TableQueryDto query);

    // جلب طاولة واحدة حسب الرقم التعريفي
    Task<Table?> GetByIdAsync(int id);

    // التحقق من وجود الطاولة
    Task<bool> ExistsAsync(int id);

    // التحقق من أن رقم الطاولة غير مستخدم (ما عدا الطاولة الحالية عند التعديل)
    Task<bool> TableNumberExistsAsync(int tableNumber, int? excludeId = null);

    // التحقق من أن الطاولة لها طلبات أو حجوزات (تمنع الحذف)
    Task<bool> HasOrdersOrReservationsAsync(int tableId);

    // إضافة طاولة جديدة
    Task<Table> AddAsync(Table table);

    // حفظ التعديلات على طاولة موجودة
    Task UpdateAsync(Table table);

    // حذف طاولة
    Task DeleteAsync(Table table);
}