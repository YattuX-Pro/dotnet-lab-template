using Lab.Application.Items.Dtos;
using Lab.Application.Items.Interfaces;
using Lab.Application.Items.Mappings;
using Lab.Domain.Items.Entities;
using Lab.Domain.Items.Repositories;

namespace Lab.Application.Items.Services;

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
        return item.ToResponse();
    }

    public async Task<ItemResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item?.ToResponse();
    }
}
