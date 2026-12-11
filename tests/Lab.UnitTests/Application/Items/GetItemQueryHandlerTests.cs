using Lab.Application.Items.Handlers;
using Lab.Application.Items.Queries;
using Lab.Domain.Items.Entities;
using Lab.UnitTests.Fakes;

namespace Lab.UnitTests.Application.Items;

public sealed class GetItemQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_renvoie_l_element_existant()
    {
        var unitOfWork = new FakeUnitOfWork();
        var item = Item.Create("Lab 01", DateTimeOffset.UnixEpoch);
        unitOfWork.Items.Add(item);
        var handler = new GetItemQueryHandler(unitOfWork);

        var response = await handler.HandleAsync(new GetItemQuery(item.Id), TestContext.Current.CancellationToken);

        response.ShouldNotBeNull().Title.ShouldBe("Lab 01");
    }

    [Fact]
    public async Task HandleAsync_renvoie_null_si_l_element_n_existe_pas()
    {
        var unitOfWork = new FakeUnitOfWork();
        var handler = new GetItemQueryHandler(unitOfWork);

        var response = await handler.HandleAsync(new GetItemQuery(Guid.NewGuid()), TestContext.Current.CancellationToken);

        response.ShouldBeNull();
        unitOfWork.SaveCount.ShouldBe(0);
    }
}
