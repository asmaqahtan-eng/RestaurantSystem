using RestaurantSystem.Core.Dtos;

namespace RestaurantSystem.Core.Interfaces;

public interface IMenuItemService
{
    Task<IEnumerable<MenuItemDto>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة من الأصناف مع البحث والفلترة والترتيب
    Task<PagedResult<MenuItemDto>> GetPagedAsync(MenuItemQueryDto query);

    Task<MenuItemDto?> GetByIdAsync(int id);

    Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto);

    Task<MenuItemDto?> UpdateAsync(int id, UpdateMenuItemDto dto);

    Task<bool> DeleteAsync(int id);
}