using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface IMenuItemRepository
{
    Task<IEnumerable<MenuItem>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة من الأصناف مع البحث والفلترة والترتيب
    Task<PagedResult<MenuItem>> GetPagedAsync(MenuItemQueryDto query);

    Task<MenuItem?> GetByIdAsync(int id);

    Task<MenuItem> AddAsync(MenuItem menuItem);

    Task UpdateAsync(MenuItem menuItem);

    Task DeleteAsync(MenuItem menuItem);

    Task<bool> ExistsAsync(int id);

    Task<bool> HasOrderItemsAsync(int menuItemId);
}