using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface IPaymentRepository
{
    // جلب كل الدفعات
    Task<IEnumerable<Payment>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة من الدفعات مع البحث والفلترة والترتيب
    Task<PagedResult<Payment>> GetPagedAsync(PaymentQueryDto query);

    // جلب دفعة واحدة حسب الرقم التعريفي
    Task<Payment?> GetByIdAsync(int id);

    // التحقق من أن الطلب موجود
    Task<bool> OrderExistsAsync(int orderId);

    // التحقق من أن الطلب له دفعة سابقة (الطلب له دفعة واحدة فقط)
    Task<bool> OrderHasPaymentAsync(int orderId);

    // إضافة دفعة جديدة، ويرجع الدفعة بعد حفظها
    Task<Payment> AddAsync(Payment payment);
}