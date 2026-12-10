namespace RestaurantSystem.Core.Dtos;

public class CreateOrderDto
{
    public int TableId { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}
