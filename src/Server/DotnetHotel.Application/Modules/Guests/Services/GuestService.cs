using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Guests;
using DotnetHotel.Domain.Modules.Guests;

namespace DotnetHotel.Application.Modules.Guests.Services;

public sealed class GuestService(IGuestRepository repository, IUnitOfWork unitOfWork) : IGuestService
{
    public async Task<PagedResult<GuestDto>> ListAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken cancellationToken)
    {
        var result = await repository.ListAsync(page, pageSize, search, isActive, cancellationToken);
        return new PagedResult<GuestDto>(result.Items.Select(ToDto).ToList(), result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<GuestDto> GetAsync(Guid id, CancellationToken cancellationToken)
        => ToDto(await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Guest", id));

    public async Task<GuestDto> CreateAsync(CreateGuestRequest request, CancellationToken cancellationToken)
    {
        var guest = new Guest(request.Name, request.Email, request.Phone, request.Nationality, request.DateOfBirth, request.Address, request.IdentityDocumentType, request.IdentityDocumentNumber, request.Notes);
        repository.Add(guest);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(guest);
    }

    public async Task<GuestDto> UpdateAsync(Guid id, UpdateGuestRequest request, CancellationToken cancellationToken)
    {
        var guest = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Guest", id);
        guest.Update(request.Name, request.Email, request.Phone, request.Nationality, request.DateOfBirth, request.Address, request.IdentityDocumentType, request.IdentityDocumentNumber, request.Notes, request.IsActive);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(guest);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var guest = await repository.FindByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException("Guest", id);
        repository.Remove(guest);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static GuestDto ToDto(Guest item) => new(
        item.Id,
        item.Name,
        item.Email,
        item.Phone,
        item.Nationality,
        item.DateOfBirth,
        item.Address,
        item.IdentityDocumentType,
        item.IdentityDocumentNumber,
        item.Notes,
        item.IsActive,
        item.CreatedAtUtc,
        item.UpdatedAtUtc);
}
