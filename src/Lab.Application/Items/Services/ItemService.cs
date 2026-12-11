using Lab.Application.Items.Dtos;
using Lab.Application.Items.Interfaces;
using Lab.Domain.Abstractions;
using Lab.Domain.Items.Entities;
using Lab.Domain.Items.Repositories;
using Mapster;

namespace Lab.Application.Items.Services;

/// <summary>
/// Cas d'utilisation : orchestre le domaine et les ports, sans connaître ni HTTP ni la base.
/// Le dépôt prépare les modifications, le Unit of Work les enregistre en une seule fois.
/// </summary>
public sealed class ItemService(IItemRepository repository, IUnitOfWork unitOfWork, TimeProvider clock) : IItemService
{
    public async Task<ItemResponse> CreateAsync(CreateItemCommand command, CancellationToken cancellationToken)
    {
        var item = Item.Create(command.Title, clock.GetUtcNow());
        repository.Add(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return item.Adapt<ItemResponse>();
    }

    public async Task<ItemResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item?.Adapt<ItemResponse>();
    }
}
