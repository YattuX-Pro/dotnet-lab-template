using Lab.Application.Messaging.Interfaces;
using Lab.Domain.Abstractions;
using Mapster;

namespace Lab.Application.Features.Items.Queries.GetItem;

/// <summary>
/// Cas d'utilisation « lire un élément » : lecture seule, aucun enregistrement.
/// </summary>
public sealed class GetItemQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetItemQuery, GetItemResponse?>
{
    public async Task<GetItemResponse?> HandleAsync(GetItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var item = await unitOfWork.Items.GetByIdAsync(request.Id, cancellationToken);
        return item?.Adapt<GetItemResponse>();
    }
}
