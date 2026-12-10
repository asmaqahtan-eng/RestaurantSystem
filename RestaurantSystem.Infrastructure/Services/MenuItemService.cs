using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class MenuItemService : IMenuItemService
{
    private readonly IMenuItemRepository _repository;
    private readonly ICategoryRepository _categoryRepository;

    public MenuItemService(IMenuItemRepository repository, ICategoryRepository categoryRepository)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
    }
    public async Task<IEnumerable<MenuItemDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();

        return items.Select(m => new MenuItemDto
        {
            Id = m.Id,
            Name = m.Name,
            Price = m.Price,
            Description = m.Description,
            CategoryId = m.CategoryId
        });
    }

    public async Task<PagedResult<MenuItemDto>> GetPagedAsync(MenuItemQueryDto query)
    {
        // الـ Repository يرجع الصفحة كـ MenuItem
        var pagedItems = await _repository.GetPagedAsync(query);

        // نحول كل صنف إلى MenuItemDto، ونحافظ على معلومات الصفحات كما هي
        return new PagedResult<MenuItemDto>
        {
            Items = pagedItems.Items.Select(m => new MenuItemDto
            {
                Id = m.Id,
                Name = m.Name,
                Price = m.Price,
                Description = m.Description,
                CategoryId = m.CategoryId
            }).ToList(),

            TotalCount = pagedItems.TotalCount,
            Page = pagedItems.Page,
            PageSize = pagedItems.PageSize
        };
    }

    public async Task<MenuItemDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item is null)
            return null;

        return new MenuItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price,
            Description = item.Description,
            CategoryId = item.CategoryId
        };
    }

    public async Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto)
    {
        // التحقق من وجود الفئة قبل الحفظ
        if (!await _categoryRepository.ExistsAsync(dto.CategoryId))
            throw new InvalidOperationException("Category not found.");
        var menuItem = new MenuItem
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            CategoryId = dto.CategoryId
        };

        var created = await _repository.AddAsync(menuItem);

        return new MenuItemDto
        {
            Id = created.Id,
            Name = created.Name,
            Price = created.Price,
            Description = created.Description,
            CategoryId = created.CategoryId
        };
    }

    public async Task<MenuItemDto?> UpdateAsync(int id, UpdateMenuItemDto dto)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item is null)
            return null;

        // إذا أرسل المستخدم فئة جديدة، نتحقق من وجودها
        if (dto.CategoryId is not null && !await _categoryRepository.ExistsAsync(dto.CategoryId.Value))
            throw new InvalidOperationException("Category not found.");

        if (dto.Name is not null)
            item.Name = dto.Name;

        if (dto.Price is not null)
            item.Price = dto.Price.Value;

        if (dto.Description is not null)
            item.Description = dto.Description;

        if (dto.CategoryId is not null)
            item.CategoryId = dto.CategoryId.Value;

        await _repository.UpdateAsync(item);

        return new MenuItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price,
            Description = item.Description,
            CategoryId = item.CategoryId
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item is null)
            return false;

        // قاعدة العمل: لا نحذف صنفاً طُلب في طلبات سابقة
        if (await _repository.HasOrderItemsAsync(id))
            throw new InvalidOperationException("Cannot delete a menu item that exists in previous orders.");

        await _repository.DeleteAsync(item);
        return true;
    }
}