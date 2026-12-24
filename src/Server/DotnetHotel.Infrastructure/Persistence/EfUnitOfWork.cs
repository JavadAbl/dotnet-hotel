using DotnetHotel.Application.Common;
using Microsoft.EntityFrameworkCore.Storage;

namespace DotnetHotel.Infrastructure.Persistence;

public sealed class EfUnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => db.SaveChangesAsync(cancellationToken);

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
        => new EfUnitOfWorkTransaction(await db.Database.BeginTransactionAsync(cancellationToken));
}
