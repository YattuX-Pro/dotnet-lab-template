using Lab.Application.Items.Dtos;
using Lab.Application.Messaging.Interfaces;

namespace Lab.Application.Items.Queries;

/// <summary>
/// Requête : lire un élément par son identifiant (GET /items/{id}). Elle ne modifie rien
/// et renvoie null si l'élément n'existe pas. Traitée par GetItemQueryHandler.
/// </summary>
public sealed record GetItemQuery(Guid Id) : IRequest<ItemResponse?>;
