using DotnetHotel.Application.Common;

namespace DotnetHotel.Application.Modules.Catalog;

public sealed record CatalogItemDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);

public sealed record CreateCatalogItemRequest(string Name, string? Description);

public sealed record UpdateCatalogItemRequest(string Name, string? Description, bool IsActive);

public interface ICatalogService
{
    Task<PagedResult<CatalogItemDto>> ListAsync(int page, int pageSize, string? search, CancellationToken cancellationToken);
    Task<CatalogItemDto> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<CatalogItemDto> CreateAsync(CreateCatalogItemRequest request, CancellationToken cancellationToken);
    Task<CatalogItemDto> UpdateAsync(Guid id, UpdateCatalogItemRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
