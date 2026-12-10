using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<CustomerDto>> GetPagedAsync(CustomerQueryDto query)
    {
        var paged = await _repository.GetPagedAsync(query);

        return new PagedResult<CustomerDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        return customer is null ? null : MapToDto(customer);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        // 1) الاسم ورقم الهاتف مطلوبان
        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new InvalidOperationException("Full name is required.");

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            throw new InvalidOperationException("Phone number is required.");

        var phone = dto.PhoneNumber.Trim();

        // 2) رقم الهاتف لا يتكرر
        if (await _repository.PhoneNumberExistsAsync(phone))
            throw new InvalidOperationException("Phone number already exists.");

        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            PhoneNumber = phone
        };

        var created = await _repository.AddAsync(customer);

        return MapToDto(created);
    }

    public async Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer is null)
            return null;

        if (dto.FullName is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new InvalidOperationException("Full name cannot be empty.");

            customer.FullName = dto.FullName.Trim();
        }

        if (dto.PhoneNumber is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                throw new InvalidOperationException("Phone number cannot be empty.");

            var phone = dto.PhoneNumber.Trim();

            // التحقق من التكرار مع استثناء الزبون نفسه
            if (await _repository.PhoneNumberExistsAsync(phone, id))
                throw new InvalidOperationException("Phone number already exists.");

            customer.PhoneNumber = phone;
        }

        await _repository.UpdateAsync(customer);

        return MapToDto(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer is null)
            return false;

        // قاعدة العمل: لا نحذف زبوناً له حجوزات
        if (await _repository.HasReservationsAsync(id))
            throw new InvalidOperationException("Cannot delete a customer that has reservations.");

        await _repository.DeleteAsync(customer);
        return true;
    }

    // تحويل الزبون (Model) إلى DTO للعرض
    private static CustomerDto MapToDto(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            FullName = customer.FullName,
            PhoneNumber = customer.PhoneNumber,
            ReservationsCount = customer.Reservations.Count
        };
    }
}