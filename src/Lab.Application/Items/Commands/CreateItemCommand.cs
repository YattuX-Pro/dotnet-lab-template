using Lab.Application.Items.Dtos;
using Lab.Application.Messaging.Interfaces;

namespace Lab.Application.Items.Commands;

/// <summary>
/// Commande : créer un élément (corps JSON de POST /items). Elle modifie l'état et renvoie
/// l'élément créé. Traitée par CreateItemCommandHandler.
/// </summary>
public sealed record CreateItemCommand(string Title) : IRequest<ItemResponse>;
