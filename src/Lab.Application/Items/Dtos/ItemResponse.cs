namespace Lab.Application.Items.Dtos;

/// <summary>
/// Données renvoyées au client. L'entité du domaine ne sort jamais de la couche Application.
/// </summary>
public sealed record ItemResponse(Guid Id, string Title, DateTimeOffset CreatedAt);
