namespace DotnetHotel.Application.Modules.Rooms;

public interface IFloorService
{
    Task<IReadOnlyList<FloorDto>> GetLayoutAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<FloorDto>> GenerateLayoutAsync(FloorLayoutRequest request, CancellationToken cancellationToken);
}
