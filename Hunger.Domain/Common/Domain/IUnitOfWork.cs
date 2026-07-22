using Microsoft.EntityFrameworkCore.Storage;

namespace Hunger.Domain.Common.Domain
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<bool> SaveEntitesAsync(CancellationToken cancellationToken = default);
        IDbContextTransaction GetDbContextTransaction();
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task SaveAndCommitTransactionAsync(IDbContextTransaction transaction);
        Task CommitTransactionAsync(IDbContextTransaction transaction);
        void RollbackTransaction();
    }
}
