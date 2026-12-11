using Lab.Domain.Items.Entities;
using Lab.Domain.Items.Repositories;

namespace Lab.UnitTests.Fakes;

/// <summary>
/// Faux dépôt en mémoire : remplace l'infrastructure sans toucher ni au domaine ni aux cas d'utilisation.
/// </summary>
internal sealed class InMemoryItemRepository : IItemRepository
{
    public List<Item> Items { get; } = [];

    public int SaveCount { get; private set; }

    public Task<Item?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Items.SingleOrDefault(item => item.Id == id));

    public void Add(Item item) => Items.Add(item);

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}
