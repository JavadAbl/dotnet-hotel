using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Guests;
using DotnetHotel.Domain.Modules.Guests;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfGuestRepository(AppDbContext db) : IGuestRepository
{
    public async Task<PagedResult<Guest>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Guests.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(item => EF.Functions.ILike(item.Name, pattern)
                || EF.Functions.ILike(item.Email, pattern)
                || (item.Phone != null && EF.Functions.ILike(item.Phone, pattern))
                || (item.IdentityDocumentType != null && EF.Functions.ILike(item.IdentityDocumentType, pattern))
                || (item.IdentityDocumentNumber != null && EF.Functions.ILike(item.IdentityDocumentNumber, pattern)));
        }

        if (isActive.HasValue)
        {
            query = query.Where(item => item.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResult<Guest>(items, page, pageSize, totalCount);
    }

    public Task<Guest?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => db.Guests.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public void Add(Guest guest) => db.Guests.Add(guest);

    public void Remove(Guest guest) => db.Guests.Remove(guest);
}
