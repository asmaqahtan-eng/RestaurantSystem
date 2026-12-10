using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Core.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة واحدة مع البحث والفلترة والترتيب
    Task<PagedResult<Category>> GetPagedAsync(CategoryQueryDto query);

    Task<Category?> GetByIdAsync(int id);

    Task<Category> AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task DeleteAsync(Category category);

    Task<bool> ExistsAsync(int id);

    Task<bool> HasMenuItemsAsync(int categoryId);
}