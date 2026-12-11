using Lab.Application.Items.Dtos;
using Lab.Application.Items.Queries;
using Lab.Application.Messaging.Interfaces;
using Lab.Domain.Abstractions;
using Mapster;

namespace Lab.Application.Items.Handlers;

/// <summary>
/// Cas d'utilisation « lire un élément » : lecture seule, aucun enregistrement.
/// </summary>
public sealed class GetItemQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetItemQuery, ItemResponse?>
{
    public async Task<ItemResponse?> HandleAsync(GetItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var item = await unitOfWork.Items.GetByIdAsync(request.Id, cancellationToken);
        return item?.Adapt<ItemResponse>();
    }
}
