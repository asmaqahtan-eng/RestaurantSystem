namespace RestaurantSystem.Core.Dtos;

public class CreateReservationDto
{
    public int CustomerId { get; set; }

    public int TableId { get; set; }

    public DateTime ReservationTime { get; set; }

    public int GuestCount { get; set; }
}