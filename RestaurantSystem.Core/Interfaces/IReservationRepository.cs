using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface IReservationRepository
{
    // ترجع كل الحجوزات (بدون تقسيم صفحات)
    Task<IEnumerable<Reservation>> GetAllAsync();

    // ترجع صفحة واحدة من الحجوزات مع البحث والفلترة والترتيب
    Task<PagedResult<Reservation>> GetPagedAsync(ReservationQueryDto query);

    // ترجع حجزاً واحداً بالرقم مع الزبون والطاولة، أو null إذا لم يوجد
    Task<Reservation?> GetByIdAsync(int id);

    // التحقق من وجود الحجز
    Task<bool> ExistsAsync(int id);

    // التحقق من تداخل الحجوزات على الطاولة نفسها خلال فترة قريبة
    // excludeId يستثني الحجز الحالي عند التعديل
    Task<bool> HasConflictAsync(int tableId, DateTime reservationTime, int? excludeId = null);

    // إضافة حجز جديد
    Task<Reservation> AddAsync(Reservation reservation);

    // حفظ التعديلات على حجز موجود
    Task UpdateAsync(Reservation reservation);

    // حذف حجز
    Task DeleteAsync(Reservation reservation);
}