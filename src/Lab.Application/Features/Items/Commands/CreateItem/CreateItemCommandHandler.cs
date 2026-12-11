using Lab.Application.Messaging.Interfaces;
using Lab.Domain.Abstractions;
using Lab.Domain.Items.Entities;
using Mapster;

namespace Lab.Application.Features.Items.Commands.CreateItem;

/// <summary>
/// Cas d'utilisation « créer un élément » : orchestre le domaine et le Unit of Work,
/// sans connaître ni HTTP ni la base, ni la journalisation (LoggingBehavior s'en charge).
/// </summary>
public sealed class CreateItemCommandHandler(IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<CreateItemCommand, CreateItemResponse>
{
    public async Task<CreateItemResponse> HandleAsync(CreateItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var item = Item.Create(request.Title, clock.GetUtcNow());
        unitOfWork.Items.Add(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return item.Adapt<CreateItemResponse>();
    }
}
