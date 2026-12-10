using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            MenuItemsCount = c.MenuItems.Count
        });
    }

    public async Task<PagedResult<CategoryDto>> GetPagedAsync(CategoryQueryDto query)
    {
        // الـ Repository يرجع الصفحة كـ Category
        var pagedCategories = await _repository.GetPagedAsync(query);

        // نحول كل فئة إلى CategoryDto، ونحافظ على معلومات الصفحات كما هي
        return new PagedResult<CategoryDto>
        {
            Items = pagedCategories.Items.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                MenuItemsCount = c.MenuItems.Count
            }).ToList(),

            TotalCount = pagedCategories.TotalCount,
            Page = pagedCategories.Page,
            PageSize = pagedCategories.PageSize
        };
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null)
            return null;

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            MenuItemsCount = category.MenuItems.Count
        };
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        var created = await _repository.AddAsync(category);

        return new CategoryDto
        {
            Id = created.Id,
            Name = created.Name,
            Description = created.Description,
            MenuItemsCount = 0
        };
    }

    public async Task<CategoryDto?> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null)
            return null;

        if (dto.Name is not null)
            category.Name = dto.Name;

        if (dto.Description is not null)
            category.Description = dto.Description;

        await _repository.UpdateAsync(category);

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            MenuItemsCount = category.MenuItems.Count
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null)
            return false;

        // قاعدة العمل: لا نحذف فئة فيها أصناف
        if (await _repository.HasMenuItemsAsync(id))
            throw new InvalidOperationException("Cannot delete a category that contains menu items.");

        await _repository.DeleteAsync(category);
        return true;
    }
}