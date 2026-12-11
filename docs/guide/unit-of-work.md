# Le Unit of Work

## Le problème

Avant, chaque dépôt avait sa propre méthode `SaveChangesAsync`. Imaginez un cas d'utilisation qui crée une commande **et** décrémente le stock :

```csharp
orders.Add(order);
await orders.SaveChangesAsync(ct);   // la commande est en base
stock.Decrease(productId, 1);
await stock.SaveChangesAsync(ct);    // et si ça plante ici ?
```

Si la deuxième écriture échoue, la base contient une commande sans mouvement de stock : les données sont incohérentes. Et en lisant le code, on ne sait plus qui est responsable d'enregistrer.

## L'idée

Le **Unit of Work** (« unité de travail ») sépare deux responsabilités :

| Qui | Rôle |
| --- | --- |
| Le dépôt (`IItemRepository`) | **prépare** les modifications : `Add`, et plus tard `Remove`, etc. Rien ne part en base. |
| Le Unit of Work (`IUnitOfWork`) | **enregistre** tout ce qui a été préparé, en une seule fois, dans une seule transaction. |
| Le cas d'utilisation (`ItemService`) | **décide quand** enregistrer : une fois, à la fin, quand toutes les règles métier sont passées. |

Le même exemple devient « tout ou rien » :

```csharp
orders.Add(order);
stock.Decrease(productId, 1);
await unitOfWork.SaveChangesAsync(ct); // les deux écritures réussissent ensemble, ou aucune
```

## Dans ce template

| Fichier | Couche | Rôle |
| --- | --- | --- |
| [IUnitOfWork.cs](../../src/Lab.Domain/Abstractions/IUnitOfWork.cs) | Domain, dossier `Abstractions/` | le port : ce dont le cas d'utilisation a besoin |
| [UnitOfWork.cs](../../src/Lab.Infrastructure/Persistence/UnitsOfWork/UnitOfWork.cs) | Infrastructure, dossier `Persistence/UnitsOfWork/` | l'implémentation EF Core |
| [ItemService.cs](../../src/Lab.Application/Items/Services/ItemService.cs) | Application | appelle `repository.Add(item)` puis `unitOfWork.SaveChangesAsync()` |
| [DependencyInjection.cs](../../src/Lab.Infrastructure/DependencyInjection.cs) | Infrastructure | `services.AddScoped<IUnitOfWork, UnitOfWork>()` |

`IUnitOfWork` est dans `Domain/Abstractions/` et non dans `Domain/Items/Repositories/` parce qu'il ne concerne pas une seule fonctionnalité : il est partagé par toutes. Les fonctionnalités suivantes (`Projects`, `Tickets`...) réutiliseront le même.

## Pourquoi c'est si court avec EF Core

Le `DbContext` d'EF Core **est déjà** un Unit of Work : son *change tracker* retient chaque entité ajoutée ou modifiée, et `SaveChanges` écrit tout dans une transaction. Notre classe `UnitOfWork` se contente donc de l'exposer derrière une interface.

Le point clé est la durée de vie **Scoped** : pendant une requête HTTP, `ItemRepository` et `UnitOfWork` reçoivent **la même instance** d'`AppDbContext`. Ce que le dépôt ajoute, le Unit of Work le voit et l'enregistre. Si le `DbContext` était recréé à chaque injection (Transient), le Unit of Work ne verrait rien.

Pourquoi ne pas injecter directement `AppDbContext` dans `ItemService` ? Parce que l'Application ne doit pas dépendre d'EF Core (le test `LayerDependencyTests` l'interdit). Avec l'interface, le cas d'utilisation reste testable avec un faux ([FakeUnitOfWork.cs](../../tests/Lab.UnitTests/Fakes/FakeUnitOfWork.cs)), sans base.

## Les transactions explicites

`SaveChangesAsync` suffit dans la plupart des cas. `ExecuteInTransactionAsync` sert quand un cas d'utilisation doit enregistrer **plusieurs fois** tout en restant « tout ou rien », par exemple pour récupérer un identifiant généré par la base avant de continuer :

```csharp
await unitOfWork.ExecuteInTransactionAsync(async ct =>
{
    orders.Add(order);
    await unitOfWork.SaveChangesAsync(ct);   // écrit, mais pas encore validé
    invoices.Add(Invoice.For(order));
}, cancellationToken);                       // enregistre le reste et valide (commit)
```

Si une exception est levée dans le bloc, la transaction est annulée (rollback) : la commande déjà écrite disparaît aussi.

## Ce que prouvent les tests

| Test | Ce qu'il prouve |
| --- | --- |
| [ItemServiceTests](../../tests/Lab.UnitTests/Application/Items/ItemServiceTests.cs) | le cas d'utilisation enregistre une seule fois, et rien du tout si une règle métier échoue |
| [UnitOfWorkTests](../../tests/Lab.IntegrationTests/Persistence/UnitOfWorkTests.cs) | contre un vrai PostgreSQL : rien n'est écrit sans `SaveChangesAsync`, et une erreur dans une transaction annule tout |
| [UnitOfWorkConventionTests](../../tests/Lab.ArchitectureTests/Conventions/UnitOfWorkConventionTests.cs) | aucun dépôt du domaine n'expose `SaveChanges` |
| [FolderConventionTests](../../tests/Lab.ArchitectureTests/Conventions/FolderConventionTests.cs) | `UnitOfWork` est dans `UnitsOfWork/`, les ports du domaine dans `Repositories/` ou `Abstractions/` |

## Exercice

Ajoutez un endpoint `DELETE /items/{id}` : une méthode `Remove(Item item)` dans `IItemRepository`, un cas d'utilisation `DeleteAsync` qui appelle `repository.Remove(item)` puis `unitOfWork.SaveChangesAsync()`. Écrivez d'abord le test unitaire avec `FakeUnitOfWork`.

## Pour aller plus loin

- [Unit of Work, Martin Fowler](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Le DbContext et sa durée de vie](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Transactions dans EF Core](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Stratégies d'exécution et transactions](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency#execution-strategies-and-transactions)
