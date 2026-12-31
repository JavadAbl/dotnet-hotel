using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Guests;
using DotnetHotel.Application.Modules.Housekeeping;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Reservations;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Reservations.Services;

public sealed class ReservationService(IReservationRepository reservationRepository, IRoomRepository roomRepository, IFloorRepository floorRepository, IGuestRepository guestRepository, IHousekeepingService housekeepingService, IUnitOfWork unitOfWork) : IReservationService
{
    private static readonly ReservationStatus[] BlockingStatuses = [ReservationStatus.Draft, ReservationStatus.Confirmed, ReservationStatus.CheckedIn];

    public async Task<IReadOnlyList<AvailabilityFloorDto>> GetAvailabilityAsync(DateOnly checkInDate, DateOnly checkOutDate, CancellationToken cancellationToken)
    {
        if (checkOutDate <= checkInDate) throw new ArgumentException("Check-out must be after check-in.");
        var rooms = await roomRepository.ListAllAsync(cancellationToken);
        var reserved = await reservationRepository.FindReservedRoomIdsAsync(checkInDate, checkOutDate, cancellationToken);
        var roomsRequiringCleaning = await housekeepingService.ListRoomsWithOpenCheckoutTasksAsync(cancellationToken);
        var floors = await floorRepository.ListAsync(cancellationToken);
        return floors.Where(item => item.IsActive).OrderBy(item => item.Number).Select(floor => new AvailabilityFloorDto(
            floor.Number,
            floor.Name,
            rooms.Where(room => room.Floor == floor.Number).OrderBy(room => room.GridRow).ThenBy(room => room.GridColumn).Select(room => new AvailabilityRoomDto(
                room.Id,
                room.RoomNumber,
                room.Floor,
                room.RoomTypeId,
                room.RoomType?.Name ?? string.Empty,
                room.HousekeepingStatus,
                room.IsActive && room.HousekeepingStatus is not HousekeepingStatus.Cleaning and not HousekeepingStatus.Maintenance && !reserved.Contains(room.Id),
                room.GridRow,
                room.GridColumn,
                room.RoomType?.DailyRate ?? 0m,
                roomsRequiringCleaning.Contains(room.Id))).ToList())).ToList();
    }

    public async Task<IReadOnlyList<ReservationDto>> ListAsync(CancellationToken cancellationToken)
        => (await reservationRepository.ListAsync(cancellationToken)).Select(ToDto).ToList();

    public async Task<ReservationDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await reservationRepository.FindByIdAsync(id, cancellationToken) ?? throw new ResourceNotFoundException("Reservation", id));

    public async Task<ReservationDto> CreateAsync(CreateReservationRequest request, CancellationToken cancellationToken)
    {
        if (request.RoomIds is null || request.RoomIds.Count == 0) throw new ArgumentException("Select at least one room.");
        var guest = await guestRepository.FindByIdAsync(request.GuestId, cancellationToken) ?? throw new ResourceNotFoundException("Guest", request.GuestId);
        if (!guest.IsActive) throw new InvalidOperationException("The guest is inactive.");
        var rooms = await roomRepository.FindByIdsAsync(request.RoomIds.Distinct().ToArray(), cancellationToken);
        if (rooms.Count != request.RoomIds.Distinct().Count()) throw new InvalidOperationException("One or more selected rooms do not exist.");
        if (rooms.Any(room => !room.IsActive || room.HousekeepingStatus is HousekeepingStatus.Cleaning or HousekeepingStatus.Maintenance)) throw new InvalidOperationException("One or more selected rooms are unavailable for reservation.");
        var reserved = await reservationRepository.FindReservedRoomIdsAsync(request.CheckInDate, request.CheckOutDate, cancellationToken);
        if (rooms.Any(room => reserved.Contains(room.Id))) throw new InvalidOperationException("One or more selected rooms are already reserved for those dates.");
        if (rooms.Any(room => room.RoomType is null)) throw new InvalidOperationException("One or more selected rooms do not have a room type and cannot be priced.");
        var nightlyRate = rooms.Sum(room => room.RoomType!.DailyRate);
        var reservation = new Reservation(guest.Id, request.CheckInDate, request.CheckOutDate, nightlyRate, request.Notes);
        foreach (var room in rooms) reservation.AddRoom(room, room.RoomType!.DailyRate);
        reservation.SetStatus(request.Status);
        reservation.UpdatePayment(request.PaymentAmount, request.PaymentStatus);
        reservationRepository.Add(reservation);
        IReadOnlyCollection<HousekeepingUrgentNotification> urgentNotifications = BlockingStatuses.Contains(request.Status)
            ? await housekeepingService.MarkRoomsUrgentAsync(request.RoomIds, cancellationToken)
            : Array.Empty<HousekeepingUrgentNotification>();
        if (request.Status == ReservationStatus.CheckedOut)
        {
            await housekeepingService.CreateCheckoutTasksAsync(reservation, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await housekeepingService.SendUrgentNotificationsAsync(urgentNotifications, cancellationToken);
        return await GetAsync(reservation.Id, cancellationToken);
    }

    public async Task<ReservationDto> SetStatusAsync(Guid id, ReservationStatus status, CancellationToken cancellationToken)
    {
        var reservation = await reservationRepository.FindByIdAsync(id, cancellationToken) ?? throw new ResourceNotFoundException("Reservation", id);
        if (status == ReservationStatus.CheckedOut
            && reservation.Status is not ReservationStatus.CheckedIn and not ReservationStatus.CheckedOut)
        {
            throw new InvalidOperationException("Only a checked-in reservation can be checked out.");
        }

        var checkingOut = status == ReservationStatus.CheckedOut && reservation.Status == ReservationStatus.CheckedIn;
        reservation.SetStatus(status);
        if (checkingOut) await housekeepingService.CreateCheckoutTasksAsync(reservation, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(reservation);
    }

    private static ReservationDto ToDto(Reservation item) => new(item.Id, item.GuestId, item.Guest?.Name ?? string.Empty, item.CheckInDate, item.CheckOutDate, item.Status, item.PaymentStatus, item.NightlyRate, item.PaymentAmount, item.TotalAmount, item.Notes, item.Rooms.Select(room => new ReservationRoomDto(room.RoomId, room.Room?.RoomNumber ?? string.Empty, room.Room?.Floor ?? 0, room.Room?.RoomType?.Name ?? string.Empty, room.DailyRate)).ToList(), item.CreatedAtUtc, item.UpdatedAtUtc);
}
