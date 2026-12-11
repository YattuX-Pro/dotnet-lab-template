using Lab.Application.Items.Dtos;

namespace Lab.Application.Items.Interfaces;

/// <summary>
/// Contrat des cas d'utilisation sur les éléments. L'API dépend de cette interface,
/// pas de la classe concrète : on peut remplacer l'implémentation (ou la simuler en test)
/// sans toucher aux endpoints.
/// </summary>
public interface IItemService
{
    Task<ItemResponse> CreateAsync(CreateItemCommand command, CancellationToken cancellationToken);

    Task<ItemResponse?> GetAsync(Guid id, CancellationToken cancellationToken);
}
