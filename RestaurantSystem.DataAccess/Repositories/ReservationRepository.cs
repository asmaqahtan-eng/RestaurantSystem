using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly AppDbContext _context;

    public ReservationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Reservation>> GetAllAsync()
    {
        return await _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Table)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<Reservation>> GetPagedAsync(ReservationQueryDto query)
    {
        // 1) نبدأ من كل الحجوزات مع الزبون والطاولة
        IQueryable<Reservation> reservations = _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Table)
            .AsNoTracking();

        // 2) البحث باسم الزبون
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            reservations = reservations.Where(r => r.Customer.FullName.Contains(search));
        }

        // 3) الفلترة حسب الطاولة
        if (query.TableId.HasValue)
        {
            reservations = reservations.Where(r => r.TableId == query.TableId.Value);
        }

        // 4) الفلترة حسب تاريخ الحجز (من وإلى)
        if (query.FromDate.HasValue)
        {
            reservations = reservations.Where(r => r.ReservationTime >= query.FromDate.Value);
        }

        if (query.ToDate.HasValue)
        {
            reservations = reservations.Where(r => r.ReservationTime <= query.ToDate.Value);
        }

        // 5) العدد الكلي قبل التقسيم على الصفحات
        var totalCount = await reservations.CountAsync();

        // 6) الترتيب: الافتراضي حسب وقت الحجز
        var sortBy = query.SortBy?.ToLower();

        reservations = sortBy == "tablenumber"
            ? (query.Descending
                ? reservations.OrderByDescending(r => r.Table.TableNumber)
                : reservations.OrderBy(r => r.Table.TableNumber))
            : (query.Descending
                ? reservations.OrderByDescending(r => r.ReservationTime)
                : reservations.OrderBy(r => r.ReservationTime));

        // 7) التقسيم على الصفحات
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

        var items = await reservations
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Reservation>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Reservation?> GetByIdAsync(int id)
    {
        return await _context.Reservations
            .Include(r => r.Customer)
            .Include(r => r.Table)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Reservations
            .AnyAsync(r => r.Id == id);
    }

    public async Task<bool> HasConflictAsync(int tableId, DateTime reservationTime, int? excludeId = null)
    {
        // فترة الحماية: ساعتان قبل وبعد وقت الحجز
        var from = reservationTime.AddHours(-2);
        var to = reservationTime.AddHours(2);

        return await _context.Reservations
            .AnyAsync(r => r.TableId == tableId
                        && r.ReservationTime > from
                        && r.ReservationTime < to
                        && (excludeId == null || r.Id != excludeId));
    }

    public async Task<Reservation> AddAsync(Reservation reservation)
    {
        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();
        return reservation;
    }

    public async Task UpdateAsync(Reservation reservation)
    {
        _context.Reservations.Update(reservation);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Reservation reservation)
    {
        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();
    }
}