using RestaurantSystem.Core.Dtos;

namespace RestaurantSystem.Core.Interfaces;

public interface ITableService
{
    // جلب كل الطاولات
    Task<IEnumerable<TableDto>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة من الطاولات مع الفلترة والترتيب
    Task<PagedResult<TableDto>> GetPagedAsync(TableQueryDto query);

    // جلب طاولة واحدة، ويرجع null إذا لم تُوجد
    Task<TableDto?> GetByIdAsync(int id);

    // إضافة طاولة جديدة
    Task<TableDto> CreateAsync(CreateTableDto dto);

    // تعديل طاولة، ويرجع null إذا لم تُوجد
    Task<TableDto?> UpdateAsync(int id, UpdateTableDto dto);

    // حذف طاولة، ويرجع false إذا لم تُوجد
    Task<bool> DeleteAsync(int id);
}