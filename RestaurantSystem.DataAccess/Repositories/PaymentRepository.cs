using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Payment>> GetAllAsync()
    {
        return await _context.Payments
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<Payment>> GetPagedAsync(PaymentQueryDto query)
    {
        // 1) نبدأ من كل الدفعات
        IQueryable<Payment> payments = _context.Payments
            .AsNoTracking();

        // 2) البحث بطريقة الدفع
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            payments = payments.Where(p => p.PaymentMethod.Contains(search));
        }

        // 3) الفلترة حسب رقم الطلب
        if (query.OrderId.HasValue)
        {
            payments = payments.Where(p => p.OrderId == query.OrderId.Value);
        }

        // 4) الفلترة حسب نطاق المبلغ
        if (query.MinAmount.HasValue)
        {
            payments = payments.Where(p => p.Amount >= query.MinAmount.Value);
        }

        if (query.MaxAmount.HasValue)
        {
            payments = payments.Where(p => p.Amount <= query.MaxAmount.Value);
        }

        // 5) الفلترة حسب نطاق التاريخ
        // من بداية يوم البداية
        if (query.FromDate.HasValue)
        {
            var from = query.FromDate.Value.Date;
            payments = payments.Where(p => p.PaidAt >= from);
        }

        // حتى نهاية يوم النهاية (أي قبل بداية اليوم التالي)
        if (query.ToDate.HasValue)
        {
            var toExclusive = query.ToDate.Value.Date.AddDays(1);
            payments = payments.Where(p => p.PaidAt < toExclusive);
        }

        // 6) العدد الكلي قبل التقسيم على الصفحات
        var totalCount = await payments.CountAsync();

        // 7) الترتيب: الافتراضي حسب وقت الدفع تصاعدياً
        var sortBy = query.SortBy?.ToLower();

        payments = sortBy == "amount"
            ? (query.Descending
                ? payments.OrderByDescending(p => p.Amount)
                : payments.OrderBy(p => p.Amount))
            : (query.Descending
                ? payments.OrderByDescending(p => p.PaidAt)
                : payments.OrderBy(p => p.PaidAt));

        // 8) التقسيم على الصفحات
        var page = query.Page < 1 ? 1 : query.Page;

        // حد أعلى 100 عنصر في الصفحة
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

        var items = await payments
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Payment>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await _context.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> OrderExistsAsync(int orderId)
    {
        return await _context.Orders
            .AnyAsync(o => o.Id == orderId);
    }

    public async Task<bool> OrderHasPaymentAsync(int orderId)
    {
        return await _context.Payments
            .AnyAsync(p => p.OrderId == orderId);
    }

    public async Task<Payment> AddAsync(Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }
}