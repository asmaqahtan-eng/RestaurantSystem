using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories
            .Include(c => c.MenuItems)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<Category>> GetPagedAsync(CategoryQueryDto query)
    {
        // 1) نبدأ من كل الفئات مع أصنافها
        IQueryable<Category> categories = _context.Categories
            .Include(c => c.MenuItems)
            .AsNoTracking();

        // 2) البحث بالاسم أو الوصف (إذا أرسل المستخدم كلمة بحث)
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            categories = categories.Where(c =>
                c.Name.Contains(search) ||
                (c.Description != null && c.Description.Contains(search)));
        }

        // 3) الفلترة حسب وجود أصناف (true = فيها أصناف، false = فارغة)
        if (query.HasMenuItems.HasValue)
        {
            categories = query.HasMenuItems.Value
                ? categories.Where(c => c.MenuItems.Any())
                : categories.Where(c => !c.MenuItems.Any());
        }

        // 4) العدد الكلي قبل التقسيم على الصفحات
        var totalCount = await categories.CountAsync();

        // 5) الترتيب: الافتراضي حسب الاسم تصاعدياً
        var sortBy = query.SortBy?.ToLower();

        categories = sortBy == "menuitems"
            ? (query.Descending
                ? categories.OrderByDescending(c => c.MenuItems.Count)
                : categories.OrderBy(c => c.MenuItems.Count))
            : (query.Descending
                ? categories.OrderByDescending(c => c.Name)
                : categories.OrderBy(c => c.Name));

        // 6) التقسيم على الصفحات
        var page = query.Page < 1 ? 1 : query.Page;

        // نحدد حداً أعلى 100 حتى لا يطلب أحد آلاف السجلات دفعة واحدة
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

        var items = await categories
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Category>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories
            .Include(c => c.MenuItems)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Categories
            .AnyAsync(c => c.Id == id);
    }

    public async Task<bool> HasMenuItemsAsync(int categoryId)
    {
        return await _context.MenuItems
            .AnyAsync(m => m.CategoryId == categoryId);
    }
}