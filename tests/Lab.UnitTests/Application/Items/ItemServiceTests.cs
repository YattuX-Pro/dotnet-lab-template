using Lab.Application.Items.Dtos;
using Lab.Application.Items.Interfaces;
using Lab.Application.Items.Services;
using Lab.UnitTests.Fakes;

namespace Lab.UnitTests.Application.Items;

// Tests de l'application avec des faux (dossier Fakes) : aucune base, aucun framework web.
public sealed class ItemServiceTests
{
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
