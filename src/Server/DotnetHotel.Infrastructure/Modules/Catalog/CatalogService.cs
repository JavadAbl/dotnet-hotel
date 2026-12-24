using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Catalog;
using DotnetHotel.Domain.Modules.Catalog;
using DotnetHotel.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Modules.Catalog;

public sealed class CatalogService(AppDbContext db) : ICatalogService
{
    public async Task<PagedResult<CatalogItemDto>> ListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.CatalogItems.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(item => EF.Functions.ILike(item.Name, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(item => item.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(item => ToDto(item))
            .ToListAsync(cancellationToken);

        return new PagedResult<CatalogItemDto>(items, page, pageSize, totalCount);
    }

    public async Task<CatalogItemDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.CatalogItems.AsNoTracking()
            .SingleOrDefaultAsync(value => value.Id == id, cancellationToken);
        return item is null ? throw new ResourceNotFoundException("Catalog item", id) : ToDto(item);
    }

    public async Task<CatalogItemDto> CreateAsync(CreateCatalogItemRequest request, CancellationToken cancellationToken)
    {
        var item = new CatalogItem(request.Name, request.Description);
        db.CatalogItems.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(item);
    }

    public async Task<CatalogItemDto> UpdateAsync(Guid id, UpdateCatalogItemRequest request, CancellationToken cancellationToken)
    {
        var item = await db.CatalogItems.SingleOrDefaultAsync(value => value.Id == id, cancellationToken);
        if (item is null)
        {
            throw new ResourceNotFoundException("Catalog item", id);
        }

        item.Update(request.Name, request.Description, request.IsActive);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(item);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await db.CatalogItems.SingleOrDefaultAsync(value => value.Id == id, cancellationToken);
        if (item is null)
        {
            throw new ResourceNotFoundException("Catalog item", id);
        }

        db.CatalogItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static CatalogItemDto ToDto(CatalogItem item) => new(
        item.Id,
        item.Name,
        item.Description,
        item.IsActive,
        item.CreatedAtUtc,
        item.UpdatedAtUtc);
}
