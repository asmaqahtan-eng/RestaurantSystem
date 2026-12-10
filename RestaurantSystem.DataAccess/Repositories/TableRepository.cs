using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class TableRepository : ITableRepository
{
    private readonly AppDbContext _context;

    public TableRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Table>> GetAllAsync()
    {
        return await _context.Tables
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<Table>> GetPagedAsync(TableQueryDto query)
    {
        // 1) نبدأ من كل الطاولات
        IQueryable<Table> tables = _context.Tables
            .AsNoTracking();

        // 2) البحث برقم الطاولة (مطابقة تامة)
        if (query.TableNumber.HasValue)
        {
            tables = tables.Where(t => t.TableNumber == query.TableNumber.Value);
        }

        // 3) الفلترة حسب الحالة
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim();
            tables = tables.Where(t => t.Status == status);
        }

        // 4) الفلترة حسب نطاق عدد المقاعد
        if (query.MinSeats.HasValue)
        {
            tables = tables.Where(t => t.Seats >= query.MinSeats.Value);
        }

        if (query.MaxSeats.HasValue)
        {
            tables = tables.Where(t => t.Seats <= query.MaxSeats.Value);
        }

        // 5) العدد الكلي قبل التقسيم على الصفحات
        var totalCount = await tables.CountAsync();

        // 6) الترتيب: الافتراضي حسب رقم الطاولة تصاعدياً
        var sortBy = query.SortBy?.ToLower();

        tables = sortBy == "seats"
            ? (query.Descending
                ? tables.OrderByDescending(t => t.Seats)
                : tables.OrderBy(t => t.Seats))
            : (query.Descending
                ? tables.OrderByDescending(t => t.TableNumber)
                : tables.OrderBy(t => t.TableNumber));

        // 7) التقسيم على الصفحات
        var page = query.Page < 1 ? 1 : query.Page;

        // حد أعلى 100 عنصر في الصفحة
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

        var items = await tables
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Table>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Table?> GetByIdAsync(int id)
    {
        return await _context.Tables
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Tables
            .AnyAsync(t => t.Id == id);
    }

    public async Task<bool> TableNumberExistsAsync(int tableNumber, int? excludeId = null)
    {
        return await _context.Tables
            .AnyAsync(t => t.TableNumber == tableNumber
                        && (excludeId == null || t.Id != excludeId));
    }

    public async Task<bool> HasOrdersOrReservationsAsync(int tableId)
    {
        return await _context.Orders.AnyAsync(o => o.TableId == tableId)
            || await _context.Reservations.AnyAsync(r => r.TableId == tableId);
    }

    public async Task<Table> AddAsync(Table table)
    {
        _context.Tables.Add(table);
        await _context.SaveChangesAsync();
        return table;
    }

    public async Task UpdateAsync(Table table)
    {
        _context.Tables.Update(table);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Table table)
    {
        _context.Tables.Remove(table);
        await _context.SaveChangesAsync();
    }
}