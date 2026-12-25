using DotnetHotel.Domain.Modules.Rooms;

namespace DotnetHotel.Application.Modules.Rooms;

public interface IFloorRepository
{
    Task<IReadOnlyList<Floor>> ListAsync(CancellationToken cancellationToken);
    Task<Floor?> FindByNumberAsync(int number, CancellationToken cancellationToken);
    void Add(Floor floor);
}
