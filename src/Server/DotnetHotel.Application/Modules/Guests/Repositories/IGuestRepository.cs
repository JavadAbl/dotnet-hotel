using DotnetHotel.Application.Common;
using DotnetHotel.Domain.Modules.Guests;

namespace DotnetHotel.Application.Modules.Guests;

public interface IGuestRepository
{
    Task<PagedResult<Guest>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<Guest?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    void Add(Guest guest);
    void Remove(Guest guest);
}
