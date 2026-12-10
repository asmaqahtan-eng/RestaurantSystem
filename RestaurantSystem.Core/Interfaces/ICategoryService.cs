using RestaurantSystem.Core.Dtos;

namespace RestaurantSystem.Core.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();

    // الدالة الجديدة: ترجع صفحة من الفئات مع البحث والفلترة والترتيب
    Task<PagedResult<CategoryDto>> GetPagedAsync(CategoryQueryDto query);

    Task<CategoryDto?> GetByIdAsync(int id);

    Task<CategoryDto> CreateAsync(CreateCategoryDto dto);

    Task<CategoryDto?> UpdateAsync(int id, UpdateCategoryDto dto);

    Task<bool> DeleteAsync(int id);
}