using DotnetHotel.Application.Common;

namespace DotnetHotel.Application.Modules.Guests;

public interface IGuestService
{
    Task<PagedResult<GuestDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken);
    Task<GuestDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<GuestDto> CreateAsync(CreateGuestRequest request, CancellationToken cancellationToken);
    Task<GuestDto> UpdateAsync(Guid id, UpdateGuestRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
