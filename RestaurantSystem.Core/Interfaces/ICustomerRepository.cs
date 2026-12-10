using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface ICustomerRepository
{
    // ترجع كل الزبائن (بدون تقسيم صفحات)
    Task<IEnumerable<Customer>> GetAllAsync();

    // ترجع صفحة واحدة من الزبائن مع البحث والترتيب
    // ملاحظة: CustomerQueryDto سننشئه في الخطوة التالية
    Task<PagedResult<Customer>> GetPagedAsync(CustomerQueryDto query);

    // ترجع زبوناً واحداً بالرقم (مع حجوزاته)، أو null إذا لم يوجد
    Task<Customer?> GetByIdAsync(int id);

    // التحقق من وجود الزبون
    Task<bool> ExistsAsync(int id);

    // التحقق من أن رقم الهاتف غير مستخدم (ما عدا الزبون الحالي عند التعديل)
    Task<bool> PhoneNumberExistsAsync(string phoneNumber, int? excludeId = null);

    // التحقق من أن الزبون له حجوزات (تمنع الحذف)
    Task<bool> HasReservationsAsync(int customerId);

    // إضافة زبون جديد
    Task<Customer> AddAsync(Customer customer);

    // حفظ التعديلات على زبون موجود
    Task UpdateAsync(Customer customer);

    // حذف زبون
    Task DeleteAsync(Customer customer);
}