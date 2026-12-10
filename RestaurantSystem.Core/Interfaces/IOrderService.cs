using RestaurantSystem.Core.Dtos;

namespace RestaurantSystem.Core.Interfaces;

public interface IOrderService
{
    // ترجع صفحة من الطلبات (بصيغة DTO) مع البحث والفلترة والترتيب
    Task<PagedResult<OrderDto>> GetPagedAsync(OrderQueryDto query);

    // ترجع طلباً واحداً بالرقم، أو null إذا لم يوجد
    Task<OrderDto?> GetByIdAsync(int id);

    // تنشئ طلباً جديداً. رقم الموظف يأتي من التوكن (userId) وليس من الـ Body
    Task<OrderDto> CreateAsync(CreateOrderDto dto, int userId);

    // تحذف طلباً بالرقم، وترجع true عند النجاح
    Task<bool> DeleteAsync(int id);
}