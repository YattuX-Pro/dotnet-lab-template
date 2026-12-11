using Lab.Application.Items;
using Lab.Domain.Items;

namespace Lab.UnitTests;

// Tests de l'application avec un faux dépôt en mémoire : on remplace l'infrastructure
// sans toucher ni au domaine ni aux cas d'utilisation.
public sealed class ItemServiceTests
{
    private sealed class InMemoryItemRepository : IItemRepository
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

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Fact]
    public async Task CreateAsync_enregistre_l_element_et_le_renvoie()
    {
        var now = new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);
        var repository = new InMemoryItemRepository();
        IItemService service = new ItemService(repository, new FixedClock(now));

        var response = await service.CreateAsync(new CreateItemCommand("Lab 01"), TestContext.Current.CancellationToken);

        repository.Items.ShouldHaveSingleItem().Id.ShouldBe(response.Id);
        repository.SaveCount.ShouldBe(1);
        response.CreatedAt.ShouldBe(now);
    }

    [Fact]
    public async Task GetAsync_renvoie_null_si_l_element_n_existe_pas()
    {
        IItemService service = new ItemService(new InMemoryItemRepository(), TimeProvider.System);

        var response = await service.GetAsync(Guid.NewGuid(), TestContext.Current.CancellationToken);

        response.ShouldBeNull();
    }
}
