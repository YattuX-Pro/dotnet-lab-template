using Lab.Domain.Items;

namespace Lab.Application.Items;

public sealed record CreateItemCommand(string Title);

public sealed record ItemResponse(Guid Id, string Title, DateTimeOffset CreatedAt)
{
    public static ItemResponse From(Item item) => new(item.Id, item.Title, item.CreatedAt);
}

/// <summary>
/// Cas d'utilisation : orchestre le domaine et les ports, sans connaître ni HTTP ni la base.
/// </summary>
public sealed class ItemService(IItemRepository repository, TimeProvider clock) : IItemService
{
    public async Task<ItemResponse> CreateAsync(CreateItemCommand command, CancellationToken cancellationToken)
    {
        var item = Item.Create(command.Title, clock.GetUtcNow());
        repository.Add(item);
        await repository.SaveChangesAsync(cancellationToken);
        return ItemResponse.From(item);
    }

    public async Task<ItemResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : ItemResponse.From(item);
    }
}
