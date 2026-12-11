using Lab.Application.Items.Dtos;
using Lab.Application.Items.Interfaces;
using Lab.Domain.Abstractions;
using Lab.Domain.Items.Entities;
using Mapster;

namespace Lab.Application.Items.Services;

/// <summary>
/// Cas d'utilisation : orchestre le domaine et les ports, sans connaître ni HTTP ni la base.
/// Il n'injecte que le Unit of Work : il y trouve les dépôts (unitOfWork.Items), qui préparent
/// les modifications, puis enregistre tout en une seule fois.
/// </summary>
public sealed class ItemService(IUnitOfWork unitOfWork, TimeProvider clock) : IItemService
{
    public async Task<ItemResponse> CreateAsync(CreateItemCommand command, CancellationToken cancellationToken)
    {
        var item = Item.Create(command.Title, clock.GetUtcNow());
        unitOfWork.Items.Add(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return item.Adapt<ItemResponse>();
    }

    public async Task<ItemResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await unitOfWork.Items.GetByIdAsync(id, cancellationToken);
        return item?.Adapt<ItemResponse>();
    }
}
