using RestaurantSystem.Core.Dtos;

namespace RestaurantSystem.Core.Interfaces;

public interface IPaymentService
{
    // جلب كل الدفعات
    Task<IEnumerable<PaymentDto>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة من الدفعات مع البحث والفلترة والترتيب
    Task<PagedResult<PaymentDto>> GetPagedAsync(PaymentQueryDto query);

    // جلب دفعة واحدة، ويرجع null إذا لم تُوجد
    Task<PaymentDto?> GetByIdAsync(int id);

    // إضافة دفعة جديدة لطلب
    Task<PaymentDto> CreateAsync(CreatePaymentDto dto);
}