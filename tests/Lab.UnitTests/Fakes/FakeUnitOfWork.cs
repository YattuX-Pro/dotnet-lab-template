using Lab.Domain.Abstractions;

namespace Lab.UnitTests.Fakes;

/// <summary>
/// Faux Unit of Work : ne touche à aucune base, il compte seulement les enregistrements.
/// Les tests vérifient ainsi qu'un cas d'utilisation enregistre une seule fois, ou pas du tout.
/// </summary>
internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public int TransactionCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        return Task.FromResult(1);
    }

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken)
    {
        TransactionCount++;
        await operation(cancellationToken);
        await SaveChangesAsync(cancellationToken);
    }
}
