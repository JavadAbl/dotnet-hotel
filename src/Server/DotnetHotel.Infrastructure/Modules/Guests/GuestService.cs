using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Guests;
using DotnetHotel.Domain.Modules.Guests;
using DotnetHotel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Modules.Guests;

public sealed class GuestService(AppDbContext db) : IGuestService
{
    public async Task<PagedResult<GuestDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = db.Guests.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(item => EF.Functions.ILike(item.Name, pattern) || EF.Functions.ILike(item.Email, pattern) || (item.Phone != null && EF.Functions.ILike(item.Phone, pattern)));
        }
        if (isActive.HasValue) query = query.Where(item => item.IsActive == isActive.Value);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<GuestDto>(items.Select(ToDto).ToList(), page, pageSize, totalCount);
    }

    public async Task<GuestDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await db.Guests.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new ResourceNotFoundException("Guest", id));

    public async Task<GuestDto> CreateAsync(CreateGuestRequest request, CancellationToken cancellationToken)
    {
        var guest = new Guest(request.Name, request.Email, request.Phone, request.Nationality, request.DateOfBirth, request.Address, request.IdentityDocumentType, request.IdentityDocumentNumber, request.Notes);
        db.Guests.Add(guest);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(guest);
    }

    public async Task<GuestDto> UpdateAsync(Guid id, UpdateGuestRequest request, CancellationToken cancellationToken)
    {
        var guest = await db.Guests.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Guest", id);
        guest.Update(request.Name, request.Email, request.Phone, request.Nationality, request.DateOfBirth, request.Address, request.IdentityDocumentType, request.IdentityDocumentNumber, request.Notes, request.IsActive);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(guest);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var guest = await db.Guests.SingleOrDefaultAsync(item => item.Id == id, cancellationToken) ?? throw new ResourceNotFoundException("Guest", id);
        db.Guests.Remove(guest);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static GuestDto ToDto(Guest item) => new(item.Id, item.Name, item.Email, item.Phone, item.Nationality, item.DateOfBirth, item.Address, item.IdentityDocumentType, item.IdentityDocumentNumber, item.Notes, item.IsActive, item.CreatedAtUtc, item.UpdatedAtUtc);
}
