using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Domain.Modules.Rooms;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence.Repositories;

public sealed class EfFloorRepository(AppDbContext db) : IFloorRepository
{
    public async Task<IReadOnlyList<Floor>> ListAsync(CancellationToken cancellationToken)
        => await db.Floors.AsNoTracking().OrderBy(item => item.Number).ToListAsync(cancellationToken);

    public Task<Floor?> FindByNumberAsync(int number, CancellationToken cancellationToken)
        => db.Floors.SingleOrDefaultAsync(item => item.Number == number, cancellationToken);

    public void Add(Floor floor) => db.Floors.Add(floor);
}
