using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;

    public PaymentService(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PaymentDto>> GetAllAsync()
    {
        var payments = await _repository.GetAllAsync();

        return payments.Select(p => new PaymentDto
        {
            Id = p.Id,
            Amount = p.Amount,
            PaymentMethod = p.PaymentMethod,
            PaidAt = p.PaidAt,
            OrderId = p.OrderId
        });
    }

    public async Task<PagedResult<PaymentDto>> GetPagedAsync(PaymentQueryDto query)
    {
        // الـ Repository يرجع الصفحة كـ Payment
        var pagedPayments = await _repository.GetPagedAsync(query);

        // نحول كل دفعة إلى PaymentDto، ونحافظ على معلومات الصفحات كما هي
        return new PagedResult<PaymentDto>
        {
            Items = pagedPayments.Items.Select(p => new PaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                PaymentMethod = p.PaymentMethod,
                PaidAt = p.PaidAt,
                OrderId = p.OrderId
            }).ToList(),

            TotalCount = pagedPayments.TotalCount,
            Page = pagedPayments.Page,
            PageSize = pagedPayments.PageSize
        };
    }

    public async Task<PaymentDto?> GetByIdAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);

        if (payment is null)
            return null;

        return new PaymentDto
        {
            Id = payment.Id,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            PaidAt = payment.PaidAt,
            OrderId = payment.OrderId
        };
    }

    public async Task<PaymentDto> CreateAsync(CreatePaymentDto dto)
    {
        // قاعدة العمل: الطلب يجب أن يكون موجوداً
        if (!await _repository.OrderExistsAsync(dto.OrderId))
            throw new InvalidOperationException("Order not found.");

        // قاعدة العمل: الطلب له دفعة واحدة فقط
        if (await _repository.OrderHasPaymentAsync(dto.OrderId))
            throw new InvalidOperationException("This order has already been paid.");

        // قاعدة العمل: المبلغ يجب أن يكون أكبر من صفر
        if (dto.Amount <= 0)
            throw new InvalidOperationException("Payment amount must be greater than zero.");

        var payment = new Payment
        {
            OrderId = dto.OrderId,
            Amount = dto.Amount,
            PaymentMethod = dto.PaymentMethod,
            PaidAt = DateTime.Now
        };

        var created = await _repository.AddAsync(payment);

        return new PaymentDto
        {
            Id = created.Id,
            Amount = created.Amount,
            PaymentMethod = created.PaymentMethod,
            PaidAt = created.PaidAt,
            OrderId = created.OrderId
        };
    }
}