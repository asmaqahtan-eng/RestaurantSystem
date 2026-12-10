using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class MenuItemRepository : IMenuItemRepository
{
    private readonly AppDbContext _context;

    public MenuItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MenuItem>> GetAllAsync()
    {
        return await _context.MenuItems
            .Include(m => m.Category)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<MenuItem>> GetPagedAsync(MenuItemQueryDto query)
    {
        // 1) نبدأ من كل الأصناف
        IQueryable<MenuItem> items = _context.MenuItems
            .AsNoTracking();

        // 2) البحث بالاسم أو الوصف
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            items = items.Where(m =>
                m.Name.Contains(search) ||
                (m.Description != null && m.Description.Contains(search)));
        }

        // 3) الفلترة حسب الفئة
        if (query.CategoryId.HasValue)
        {
            items = items.Where(m => m.CategoryId == query.CategoryId.Value);
        }

        // 4) الفلترة حسب نطاق السعر
        if (query.MinPrice.HasValue)
        {
            items = items.Where(m => m.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            items = items.Where(m => m.Price <= query.MaxPrice.Value);
        }

        // 5) العدد الكلي قبل التقسيم على الصفحات
        var totalCount = await items.CountAsync();

        // 6) الترتيب: الافتراضي حسب الاسم تصاعدياً
        var sortBy = query.SortBy?.ToLower();

        items = sortBy == "price"
            ? (query.Descending
                ? items.OrderByDescending(m => m.Price)
                : items.OrderBy(m => m.Price))
            : (query.Descending
                ? items.OrderByDescending(m => m.Name)
                : items.OrderBy(m => m.Name));

        // 7) التقسيم على الصفحات
        var page = query.Page < 1 ? 1 : query.Page;

        // حد أعلى 100 عنصر في الصفحة
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

        var result = await items
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<MenuItem>
        {
            Items = result,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<MenuItem?> GetByIdAsync(int id)
    {
        return await _context.MenuItems
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<MenuItem> AddAsync(MenuItem menuItem)
    {
        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync();
        return menuItem;
    }

    public async Task UpdateAsync(MenuItem menuItem)
    {
        _context.MenuItems.Update(menuItem);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(MenuItem menuItem)
    {
        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.MenuItems
            .AnyAsync(m => m.Id == id);
    }

    public async Task<bool> HasOrderItemsAsync(int menuItemId)
    {
        return await _context.OrderItems
            .AnyAsync(oi => oi.MenuItemId == menuItemId);
    }
}