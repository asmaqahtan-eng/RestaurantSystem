using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class TableService : ITableService
{
    private readonly ITableRepository _repository;

    public TableService(ITableRepository repository)
    {
        _repository = repository;
    }

    // القيم المسموحة لحالة الطاولة
    private static readonly string[] AllowedStatuses = { "Available", "Reserved", "Occupied" };

    // تتحقق أن الحالة من القيم المسموحة، وإلا ترمي خطأ
    private static void ValidateStatus(string status)
    {
        if (!AllowedStatuses.Contains(status))
            throw new InvalidOperationException("Invalid table status. Allowed values: Available, Reserved, Occupied.");
    }

    public async Task<IEnumerable<TableDto>> GetAllAsync()
    {
        var tables = await _repository.GetAllAsync();

        return tables.Select(t => new TableDto
        {
            Id = t.Id,
            TableNumber = t.TableNumber,
            Seats = t.Seats,
            Status = t.Status
        });
    }

    public async Task<PagedResult<TableDto>> GetPagedAsync(TableQueryDto query)
    {
        // الـ Repository يرجع الصفحة كـ Table
        var pagedTables = await _repository.GetPagedAsync(query);

        // نحول كل طاولة إلى TableDto، ونحافظ على معلومات الصفحات كما هي
        return new PagedResult<TableDto>
        {
            Items = pagedTables.Items.Select(t => new TableDto
            {
                Id = t.Id,
                TableNumber = t.TableNumber,
                Seats = t.Seats,
                Status = t.Status
            }).ToList(),

            TotalCount = pagedTables.TotalCount,
            Page = pagedTables.Page,
            PageSize = pagedTables.PageSize
        };
    }

    public async Task<TableDto?> GetByIdAsync(int id)
    {
        var table = await _repository.GetByIdAsync(id);

        if (table is null)
            return null;

        return new TableDto
        {
            Id = table.Id,
            TableNumber = table.TableNumber,
            Seats = table.Seats,
            Status = table.Status
        };
    }

    public async Task<TableDto> CreateAsync(CreateTableDto dto)
    {
        // قاعدة العمل: رقم الطاولة لا يتكرر
        if (await _repository.TableNumberExistsAsync(dto.TableNumber))
            throw new InvalidOperationException("Table number already exists.");

        ValidateStatus(dto.Status);

        var table = new Table
        {
            TableNumber = dto.TableNumber,
            Seats = dto.Seats,
            Status = dto.Status
        };

        var created = await _repository.AddAsync(table);

        return new TableDto
        {
            Id = created.Id,
            TableNumber = created.TableNumber,
            Seats = created.Seats,
            Status = created.Status
        };
    }

    public async Task<TableDto?> UpdateAsync(int id, UpdateTableDto dto)
    {
        // نتحقق من وجود الطاولة أولاً
        var table = await _repository.GetByIdAsync(id);

        if (table is null)
            return null;

        if (dto.Status is not null)
            ValidateStatus(dto.Status);

        if (dto.TableNumber is not null)
        {
            // نتحقق من التكرار مع استثناء الطاولة نفسها
            if (await _repository.TableNumberExistsAsync(dto.TableNumber.Value, id))
                throw new InvalidOperationException("Table number already exists.");

            table.TableNumber = dto.TableNumber.Value;
        }

        if (dto.Seats is not null)
            table.Seats = dto.Seats.Value;

        if (dto.Status is not null)
            table.Status = dto.Status;

        await _repository.UpdateAsync(table);

        return new TableDto
        {
            Id = table.Id,
            TableNumber = table.TableNumber,
            Seats = table.Seats,
            Status = table.Status
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var table = await _repository.GetByIdAsync(id);

        if (table is null)
            return false;

        // قاعدة العمل: لا نحذف طاولة لها طلبات أو حجوزات
        if (await _repository.HasOrdersOrReservationsAsync(id))
            throw new InvalidOperationException("Cannot delete a table that has orders or reservations.");

        await _repository.DeleteAsync(table);
        return true;
    }
}