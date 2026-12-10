using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    // كل الطلبات مع أصنافها والطاولة والموظف
    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .Include(o => o.Payment)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<Order>> GetPagedAsync(OrderQueryDto query)
    {
        // 1) نبدأ من كل الطلبات مع علاقاتها
        IQueryable<Order> orders = _context.Orders
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .Include(o => o.Payment)
            .AsNoTracking();

        // 2) البحث في حالة الطلب
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            orders = orders.Where(o => o.Status.Contains(search));
        }

        // 3) الفلترة حسب الحالة
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            orders = orders.Where(o => o.Status == query.Status);
        }

        // 4) الفلترة حسب الطاولة
        if (query.TableId.HasValue)
        {
            orders = orders.Where(o => o.TableId == query.TableId.Value);
        }

        // 5) الفلترة حسب التاريخ (من وإلى)
        if (query.FromDate.HasValue)
        {
            orders = orders.Where(o => o.OrderDate >= query.FromDate.Value);
        }

        if (query.ToDate.HasValue)
        {
            orders = orders.Where(o => o.OrderDate <= query.ToDate.Value);
        }

        // 6) العدد الكلي قبل التقسيم على الصفحات
        var totalCount = await orders.CountAsync();

        // 7) الترتيب: الافتراضي حسب تاريخ الطلب
        var sortBy = query.SortBy?.ToLower();

        orders = sortBy == "tableid"
            ? (query.Descending
                ? orders.OrderByDescending(o => o.TableId)
                : orders.OrderBy(o => o.TableId))
            : (query.Descending
                ? orders.OrderByDescending(o => o.OrderDate)
                : orders.OrderBy(o => o.OrderDate));

        // 8) التقسيم على الصفحات
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

        var items = await orders
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Order>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.MenuItem)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order> AddAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Order order)
    {
        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Orders
            .AnyAsync(o => o.Id == id);
    }
}