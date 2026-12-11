using Lab.Application.Items.Dtos;
using Lab.Application.Items.Interfaces;
using Lab.Application.Items.Services;
using Lab.Domain.Exceptions;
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
        var unitOfWork = new FakeUnitOfWork();
        IItemService service = new ItemService(repository, unitOfWork, new FixedClock(now));

        var response = await service.CreateAsync(new CreateItemCommand("Lab 01"), TestContext.Current.CancellationToken);

        repository.Items.ShouldHaveSingleItem().Id.ShouldBe(response.Id);
        response.CreatedAt.ShouldBe(now);
    }

    [Fact]
    public async Task CreateAsync_valide_par_un_seul_enregistrement_du_unit_of_work()
    {
        var unitOfWork = new FakeUnitOfWork();
        IItemService service = new ItemService(new InMemoryItemRepository(), unitOfWork, TimeProvider.System);

        await service.CreateAsync(new CreateItemCommand("Lab 01"), TestContext.Current.CancellationToken);

        unitOfWork.SaveCount.ShouldBe(1);
    }

    [Fact]
    public async Task CreateAsync_n_enregistre_rien_si_une_regle_metier_echoue()
    {
        var repository = new InMemoryItemRepository();
        var unitOfWork = new FakeUnitOfWork();
        IItemService service = new ItemService(repository, unitOfWork, TimeProvider.System);

        await Should.ThrowAsync<DomainException>(
            () => service.CreateAsync(new CreateItemCommand(""), TestContext.Current.CancellationToken));

        repository.Items.ShouldBeEmpty();
        unitOfWork.SaveCount.ShouldBe(0);
    }

    [Fact]
    public async Task GetAsync_renvoie_null_si_l_element_n_existe_pas()
    {
        var unitOfWork = new FakeUnitOfWork();
        IItemService service = new ItemService(new InMemoryItemRepository(), unitOfWork, TimeProvider.System);

        var response = await service.GetAsync(Guid.NewGuid(), TestContext.Current.CancellationToken);

        response.ShouldBeNull();
        unitOfWork.SaveCount.ShouldBe(0);
    }
}
