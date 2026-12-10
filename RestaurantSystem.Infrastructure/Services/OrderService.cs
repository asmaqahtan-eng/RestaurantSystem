using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ITableRepository _tableRepository;
    private readonly IMenuItemRepository _menuItemRepository;

    public OrderService(
        IOrderRepository orderRepository,
        ITableRepository tableRepository,
        IMenuItemRepository menuItemRepository)
    {
        _orderRepository = orderRepository;
        _tableRepository = tableRepository;
        _menuItemRepository = menuItemRepository;
    }

    public async Task<PagedResult<OrderDto>> GetPagedAsync(OrderQueryDto query)
    {
        var paged = await _orderRepository.GetPagedAsync(query);

        return new PagedResult<OrderDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);

        return order is null ? null : MapToDto(order);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto, int userId)
    {
        // 1) الطاولة يجب أن تكون موجودة
        var table = await _tableRepository.GetByIdAsync(dto.TableId);
        if (table is null)
            throw new InvalidOperationException("Table not found.");

        // 2) الطلب يجب أن يحتوي صنفاً واحداً على الأقل
        if (dto.Items is null || dto.Items.Count == 0)
            throw new InvalidOperationException("Order must contain at least one item.");

        var order = new Order
        {
            TableId = dto.TableId,
            UserId = userId,
            OrderDate = DateTime.Now,
            Status = "New"
        };

        foreach (var itemDto in dto.Items)
        {
            // 3) الكمية يجب أن تكون أكبر من صفر
            if (itemDto.Quantity <= 0)
                throw new InvalidOperationException("Quantity must be greater than zero.");

            // 4) الصنف يجب أن يكون موجوداً
            var menuItem = await _menuItemRepository.GetByIdAsync(itemDto.MenuItemId);
            if (menuItem is null)
                throw new InvalidOperationException("Menu item not found.");

            // 5) السعر يُؤخذ من قاعدة البيانات وليس من المستخدم
            order.OrderItems.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                Quantity = itemDto.Quantity,
                UnitPrice = menuItem.Price
            });
        }

        var created = await _orderRepository.AddAsync(order);

        // 6) نعيد تحميل الطلب كاملاً ليظهر اسم الطاولة والأصناف في الرد
        var saved = await _orderRepository.GetByIdAsync(created.Id);

        return MapToDto(saved!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);

        if (order is null)
            return false;

        // 7) قاعدة العمل: لا يُحذف طلب مدفوع
        if (order.Payment is not null)
            throw new InvalidOperationException("Cannot delete a paid order.");

        await _orderRepository.DeleteAsync(order);
        return true;
    }

    // تحويل الطلب (Model) إلى DTO للعرض
    private static OrderDto MapToDto(Order order)
    {
        var items = order.OrderItems.Select(oi => new OrderItemDto
        {
            Id = oi.Id,
            MenuItemName = oi.MenuItem.Name,
            Quantity = oi.Quantity,
            UnitPrice = oi.UnitPrice,
            LineTotal = oi.Quantity * oi.UnitPrice
        }).ToList();

        return new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TableId = order.TableId,
            Items = items,
            TotalAmount = items.Sum(i => i.LineTotal)
        };
    }
}