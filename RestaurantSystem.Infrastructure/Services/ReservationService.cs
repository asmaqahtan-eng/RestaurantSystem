using RestaurantSystem.Core.Dtos;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Core.Models;

namespace RestaurantSystem.Infrastructure.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ITableRepository _tableRepository;

    public ReservationService(
        IReservationRepository reservationRepository,
        ICustomerRepository customerRepository,
        ITableRepository tableRepository)
    {
        _reservationRepository = reservationRepository;
        _customerRepository = customerRepository;
        _tableRepository = tableRepository;
    }

    public async Task<PagedResult<ReservationDto>> GetPagedAsync(ReservationQueryDto query)
    {
        var paged = await _reservationRepository.GetPagedAsync(query);

        return new PagedResult<ReservationDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<ReservationDto?> GetByIdAsync(int id)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);

        return reservation is null ? null : MapToDto(reservation);
    }

    public async Task<ReservationDto> CreateAsync(CreateReservationDto dto)
    {
        // 1) الزبون يجب أن يكون موجوداً
        if (!await _customerRepository.ExistsAsync(dto.CustomerId))
            throw new InvalidOperationException("Customer not found.");

        // 2) الطاولة يجب أن تكون موجودة
        var table = await _tableRepository.GetByIdAsync(dto.TableId);
        if (table is null)
            throw new InvalidOperationException("Table not found.");

        // 3) عدد الأشخاص يجب أن يكون أكبر من صفر
        if (dto.GuestCount <= 0)
            throw new InvalidOperationException("Guest count must be greater than zero.");

        // 4) عدد الأشخاص لا يتجاوز مقاعد الطاولة
        if (dto.GuestCount > table.Seats)
            throw new InvalidOperationException("Guest count exceeds table seats.");

        // 5) منع تداخل الحجوزات على الطاولة نفسها (ساعتان)
        if (await _reservationRepository.HasConflictAsync(dto.TableId, dto.ReservationTime))
            throw new InvalidOperationException("Table is already reserved at this time.");

        var reservation = new Reservation
        {
            CustomerId = dto.CustomerId,
            TableId = dto.TableId,
            ReservationTime = dto.ReservationTime,
            GuestCount = dto.GuestCount
        };

        var created = await _reservationRepository.AddAsync(reservation);

        // نعيد تحميل الحجز ليظهر اسم الزبون ورقم الطاولة في الرد
        var saved = await _reservationRepository.GetByIdAsync(created.Id);

        return MapToDto(saved!);
    }

    public async Task<ReservationDto?> UpdateAsync(int id, UpdateReservationDto dto)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);

        if (reservation is null)
            return null;

        // الطاولة الجديدة (إن تغيّرت) أو الحالية
        var tableId = dto.TableId ?? reservation.TableId;
        var time = dto.ReservationTime ?? reservation.ReservationTime;
        var guests = dto.GuestCount ?? reservation.GuestCount;

        var table = await _tableRepository.GetByIdAsync(tableId);
        if (table is null)
            throw new InvalidOperationException("Table not found.");

        if (guests <= 0)
            throw new InvalidOperationException("Guest count must be greater than zero.");

        if (guests > table.Seats)
            throw new InvalidOperationException("Guest count exceeds table seats.");

        // نستثني الحجز نفسه من فحص التداخل
        if (await _reservationRepository.HasConflictAsync(tableId, time, id))
            throw new InvalidOperationException("Table is already reserved at this time.");

        reservation.TableId = tableId;
        reservation.ReservationTime = time;
        reservation.GuestCount = guests;

        await _reservationRepository.UpdateAsync(reservation);

        // نعيد تحميل الحجز لتحديث اسم الطاولة في الرد
        var saved = await _reservationRepository.GetByIdAsync(id);

        return MapToDto(saved!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);

        if (reservation is null)
            return false;

        await _reservationRepository.DeleteAsync(reservation);
        return true;
    }

    // تحويل الحجز (Model) إلى DTO للعرض
    private static ReservationDto MapToDto(Reservation reservation)
    {
        return new ReservationDto
        {
            Id = reservation.Id,
            ReservationTime = reservation.ReservationTime,
            GuestCount = reservation.GuestCount,
            CustomerId = reservation.CustomerId,
            CustomerName = reservation.Customer.FullName,
            TableId = reservation.TableId,
            TableNumber = reservation.Table.TableNumber
        };
    }
}