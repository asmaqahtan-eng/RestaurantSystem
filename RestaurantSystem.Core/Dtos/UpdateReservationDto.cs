namespace RestaurantSystem.Core.Dtos;

public class UpdateReservationDto
{
    public int? TableId { get; set; }

    public DateTime? ReservationTime { get; set; }

    public int? GuestCount { get; set; }
}