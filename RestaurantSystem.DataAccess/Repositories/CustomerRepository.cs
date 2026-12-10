using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.DataAccess.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        return await _context.Customers
            .Include(c => c.Reservations)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<PagedResult<Customer>> GetPagedAsync(CustomerQueryDto query)
    {
        // 1) نبدأ من كل الزبائن مع حجوزاتهم
        IQueryable<Customer> customers = _context.Customers
            .Include(c => c.Reservations)
            .AsNoTracking();

        // 2) البحث بالاسم أو رقم الهاتف
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            customers = customers.Where(c =>
                c.FullName.Contains(search) ||
                c.PhoneNumber.Contains(search));
        }

        // 3) العدد الكلي قبل التقسيم على الصفحات
        var totalCount = await customers.CountAsync();

        // 4) الترتيب: الافتراضي حسب الاسم
        var sortBy = query.SortBy?.ToLower();

        customers = sortBy == "reservations"
            ? (query.Descending
                ? customers.OrderByDescending(c => c.Reservations.Count)
                : customers.OrderBy(c => c.Reservations.Count))
            : (query.Descending
                ? customers.OrderByDescending(c => c.FullName)
                : customers.OrderBy(c => c.FullName));

        // 5) التقسيم على الصفحات
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, 100);

        var items = await customers
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Customer>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(c => c.Reservations)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Customers
            .AnyAsync(c => c.Id == id);
    }

    public async Task<bool> PhoneNumberExistsAsync(string phoneNumber, int? excludeId = null)
    {
        return await _context.Customers
            .AnyAsync(c => c.PhoneNumber == phoneNumber
                        && (excludeId == null || c.Id != excludeId));
    }

    public async Task<bool> HasReservationsAsync(int customerId)
    {
        return await _context.Reservations
            .AnyAsync(r => r.CustomerId == customerId);
    }

    public async Task<Customer> AddAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Customer customer)
    {
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
    }
}