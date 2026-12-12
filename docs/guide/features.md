# Ranger l'Application par feature (vertical slices)

## Le problème

Avant, l'Application était rangée **par rôle** : un dossier `Commands/`, un dossier `Handlers/`, un dossier `Dtos/`, un dossier `Mappings/`. Pour comprendre « créer un élément », il fallait ouvrir quatre dossiers. Et plus la feature grossit, plus chaque dossier devient une longue liste sans lien entre ses fichiers.

## L'idée

On range **par feature, puis par cas d'utilisation**. Tout ce qui sert à un cas d'utilisation vit dans **un seul dossier** : on l'appelle une *tranche verticale* (vertical slice), parce qu'elle traverse tout, du message reçu à la réponse renvoyée.

```
src/Lab.Application/Features/
└── Items/                              une feature
    ├── Commands/                       uniquement des commandes (elles modifient)
    │   └── CreateItem/                 un cas d'utilisation = un dossier
    │       ├── CreateItemCommand.cs        le message reçu
    │       ├── CreateItemCommandHandler.cs   le travail
    │       ├── CreateItemCommandValidator.cs les règles de forme (FluentValidation)
    │       └── CreateItemResponse.cs         ce qui est renvoyé
    └── Queries/                        uniquement des requêtes (elles lisent)
        └── GetItem/
            ├── GetItemQuery.cs
            ├── GetItemQueryHandler.cs
            └── GetItemResponse.cs
```

Les règles restent les mêmes qu'ailleurs : **un type par fichier**, et **le namespace suit le dossier** (`Lab.Application.Features.Items.Commands.CreateItem`).

## Chaque cas d'utilisation a ses propres DTO

`CreateItemResponse` et `GetItemResponse` ont aujourd'hui les mêmes propriétés. On les garde séparées quand même : chaque tranche peut évoluer sans casser l'autre. Si demain la lecture doit renvoyer en plus le nombre de projets liés, on modifie `GetItemResponse` seule, et la création n'est pas touchée.

## Pas de configuration Mapster par feature

Mapster associe tout seul les propriétés qui portent **le même nom** : `item.Adapt<GetItemResponse>()` remplit `Id`, `Title` et `CreatedAt` depuis l'entité `Item`. Il n'y a donc rien à configurer : il suffit de bien nommer les propriétés du DTO.

Le danger : une propriété du DTO sans équivalent dans l'entité resterait vide, sans erreur. Le test [MappingConventionTests](../../tests/Lab.UnitTests/Application/Mappings/MappingConventionTests.cs) l'empêche, toujours sans configuration : pour chaque `...Response` de `Features/<Feature>`, il vérifie que l'entité de `Domain/<Feature>/Entities` fournit toutes ses propriétés.

Si un nom doit vraiment différer, construisez la réponse à la main dans le handler (`new GetItemResponse(item.Id, ...)`) : c'est explicite et ça reste dans la tranche.

## Ajouter un cas d'utilisation

Exemple : renommer un élément.

1. Créez le dossier `Features/Items/Commands/RenameItem/`.
2. Ajoutez-y `RenameItemCommand` (qui implémente `IRequest<RenameItemResponse>`), `RenameItemCommandHandler`, `RenameItemResponse` et, si la commande a des règles de forme, `RenameItemCommandValidator`.
3. Ajoutez l'endpoint dans `ItemEndpoints`, qui appelle `sender.SendAsync(command)`.

C'est tout : `AddApplication()` trouve le handler et le validateur tout seul, `LoggingBehavior` et `ValidationBehavior` s'appliquent, et Mapster n'a besoin d'aucune configuration.

Pour une nouvelle feature (par exemple `Projects`), créez `Features/Projects/Commands/` et `Features/Projects/Queries/`, et l'entité dans `Domain/Projects/Entities/`.

## Ce que vérifient les tests

| Test | Ce qu'il vérifie |
| --- | --- |
| [FolderConventionTests](../../tests/Lab.ArchitectureTests/Conventions/FolderConventionTests.cs) | une commande est dans `Features/<Feature>/Commands/<Cas>/`, une requête dans `Queries/<Cas>/`, le dossier porte le nom du cas (`CreateItemCommand` dans `CreateItem/`), et le handler comme le validateur sont à côté de leur message |
| [MessagingConventionTests](../../tests/Lab.ArchitectureTests/Conventions/MessagingConventionTests.cs) | chaque commande ou requête a exactement un handler |
| [MappingConventionTests](../../tests/Lab.UnitTests/Application/Mappings/MappingConventionTests.cs) | chaque propriété d'une réponse a une source dans l'entité |

## Exercice

Ajoutez la requête `ListItems` (`GET /items`) qui renvoie tous les éléments : dossier `Features/Items/Queries/ListItems/`, avec `ListItemsQuery`, `ListItemsQueryHandler` et `ListItemsResponse`. Il faudra ajouter une méthode au dépôt `IItemRepository`. Écrivez d'abord le test du handler avec `FakeUnitOfWork`.

## Pour aller plus loin

- [Vertical Slice Architecture, Jimmy Bogard](https://www.jimmybogard.com/vertical-slice-architecture/)
- [Mapster : correspondance par nom](https://github.com/MapsterMapper/Mapster/wiki/Basic-usages)
