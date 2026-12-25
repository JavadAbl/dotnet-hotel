using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms.Services;

public sealed class RoomTypeService(IRoomTypeRepository repository, IUnitOfWork unitOfWork) : IRoomTypeService
{
    public async Task<PagedResult<RoomTypeDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        var result = await repository.ListAsync(page, pageSize, search, isActive, cancellationToken);
        return new PagedResult<RoomTypeDto>(result.Items.Select(ToDto).ToList(), result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<RoomTypeDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Room type", id));

    public async Task<RoomTypeDto> CreateAsync(CreateRoomTypeRequest request, CancellationToken cancellationToken)
    {
        var normalizedName = request.Name?.Trim() ?? string.Empty;
        if (await repository.ExistsByNameAsync(normalizedName, null, cancellationToken))
        {
            throw new InvalidOperationException("A room type with this name already exists.");
        }

        var type = new RoomType(normalizedName, request.Description, request.MaximumOccupancy, request.BedConfiguration, request.DailyRate);
        repository.Add(type);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(type);
    }

    public async Task<RoomTypeDto> UpdateAsync(Guid id, UpdateRoomTypeRequest request, CancellationToken cancellationToken)
    {
        var type = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Room type", id);
        var normalizedName = request.Name?.Trim() ?? string.Empty;
        if (await repository.ExistsByNameAsync(normalizedName, id, cancellationToken))
        {
            throw new InvalidOperationException("A room type with this name already exists.");
        }

        type.Update(normalizedName, request.Description, request.MaximumOccupancy, request.BedConfiguration, request.IsActive, request.DailyRate);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(type);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var type = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Room type", id);
        if (await repository.HasRoomsAsync(id, cancellationToken))
        {
            throw new InvalidOperationException("Room types referenced by rooms cannot be deleted. Deactivate the type instead.");
        }

        repository.Remove(type);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    internal static RoomTypeDto ToDto(RoomType item) => new(item.Id, item.Name, item.Description, item.MaximumOccupancy, item.BedConfiguration, item.IsActive, item.CreatedAtUtc, item.UpdatedAtUtc, item.DailyRate);
}
