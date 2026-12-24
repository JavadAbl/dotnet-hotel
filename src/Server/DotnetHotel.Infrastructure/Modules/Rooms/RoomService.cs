using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Infrastructure.Persistence;
using DotnetHotel.Infrastructure.Persistence.Repositories;

namespace DotnetHotel.Infrastructure.Modules.Rooms;

public sealed class RoomTypeService : IRoomTypeService
{
    private readonly IRoomTypeService inner;

    public RoomTypeService(AppDbContext db)
        : this(new EfRoomTypeRepository(db), new EfUnitOfWork(db))
    {
    }

    public RoomTypeService(IRoomTypeRepository repository, IUnitOfWork unitOfWork)
        => inner = new DotnetHotel.Application.Modules.Rooms.Services.RoomTypeService(repository, unitOfWork);

    public Task<PagedResult<RoomTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
        => inner.ListAsync(page, pageSize, search, isActive, cancellationToken);

    public Task<RoomTypeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => inner.GetAsync(id, cancellationToken);

    public Task<RoomTypeDto> CreateAsync(CreateRoomTypeRequest request, CancellationToken cancellationToken)
        => inner.CreateAsync(request, cancellationToken);

    public Task<RoomTypeDto> UpdateAsync(Guid id, UpdateRoomTypeRequest request, CancellationToken cancellationToken)
        => inner.UpdateAsync(id, request, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        => inner.DeleteAsync(id, cancellationToken);
}

public sealed class RoomService : IRoomService
{
    private readonly IRoomService inner;

    public RoomService(AppDbContext db)
        : this(new EfRoomRepository(db), new EfUnitOfWork(db))
    {
    }

    public RoomService(IRoomRepository repository, IUnitOfWork unitOfWork)
        => inner = new DotnetHotel.Application.Modules.Rooms.Services.RoomService(repository, unitOfWork);

    public Task<PagedResult<RoomDto>> ListAsync(int page, int pageSize, string? search, Guid? roomTypeId, DotnetHotel.Domain.Modules.Rooms.HousekeepingStatus? housekeepingStatus, bool? isActive, CancellationToken cancellationToken)
        => inner.ListAsync(page, pageSize, search, roomTypeId, housekeepingStatus, isActive, cancellationToken);

    public Task<RoomDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => inner.GetAsync(id, cancellationToken);

    public Task<RoomDto> CreateAsync(CreateRoomRequest request, CancellationToken cancellationToken)
        => inner.CreateAsync(request, cancellationToken);

    public Task<RoomDto> UpdateAsync(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken)
        => inner.UpdateAsync(id, request, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        => inner.DeleteAsync(id, cancellationToken);
}
