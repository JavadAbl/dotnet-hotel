using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Guests;
using DotnetHotel.Infrastructure.Persistence;
using DotnetHotel.Infrastructure.Persistence.Repositories;

namespace DotnetHotel.Infrastructure.Modules.Guests;

public sealed class GuestService : IGuestService
{
    private readonly IGuestService inner;

    public GuestService(AppDbContext db)
        : this(new EfGuestRepository(db), new EfUnitOfWork(db))
    {
    }

    public GuestService(IGuestRepository repository, IUnitOfWork unitOfWork)
        => inner = new DotnetHotel.Application.Modules.Guests.Services.GuestService(repository, unitOfWork);

    public Task<PagedResult<GuestDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
        => inner.ListAsync(page, pageSize, search, isActive, cancellationToken);

    public Task<GuestDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => inner.GetAsync(id, cancellationToken);

    public Task<GuestDto> CreateAsync(CreateGuestRequest request, CancellationToken cancellationToken)
        => inner.CreateAsync(request, cancellationToken);

    public Task<GuestDto> UpdateAsync(Guid id, UpdateGuestRequest request, CancellationToken cancellationToken)
        => inner.UpdateAsync(id, request, cancellationToken);

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        => inner.DeleteAsync(id, cancellationToken);
}
