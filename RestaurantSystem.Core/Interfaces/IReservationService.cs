using RestaurantSystem.Core.Dtos;

namespace RestaurantSystem.Core.Interfaces;

public interface IReservationService
{
    // ترجع صفحة من الحجوزات (بصيغة DTO) مع البحث والفلترة والترتيب
    Task<PagedResult<ReservationDto>> GetPagedAsync(ReservationQueryDto query);

    // ترجع حجزاً واحداً بالرقم، أو null إذا لم يوجد
    Task<ReservationDto?> GetByIdAsync(int id);

    // تنشئ حجزاً جديداً بعد التحقق من قواعد العمل
    Task<ReservationDto> CreateAsync(CreateReservationDto dto);

    // تعدّل حجزاً موجوداً، وترجع null إذا لم يوجد
    Task<ReservationDto?> UpdateAsync(int id, UpdateReservationDto dto);

    // تحذف حجزاً، وترجع true عند النجاح
    Task<bool> DeleteAsync(int id);
}