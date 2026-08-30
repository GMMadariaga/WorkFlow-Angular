namespace WorkFlow.Domain.Interfaces;

/// <summary>
/// Abstracts the transaction boundary.
/// Application layer calls SaveChangesAsync; Infrastructure commits the transaction.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
