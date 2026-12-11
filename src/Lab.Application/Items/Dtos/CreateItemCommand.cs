namespace Lab.Application.Items.Dtos;

/// <summary>
/// Données reçues pour créer un élément (corps JSON de POST /items).
/// </summary>
public sealed record CreateItemCommand(string Title);
