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

Le **Unit of Work** (« unité de travail ») est le point d'entrée unique vers la base. Il **rassemble tous les dépôts** et sépare les responsabilités :

| Qui | Rôle |
| --- | --- |
| Le dépôt (`IItemRepository`) | **prépare** les modifications : `Add`, et plus tard `Remove`, etc. Rien ne part en base. |
| Le Unit of Work (`IUnitOfWork`) | **donne accès aux dépôts** (`unitOfWork.Items`) et **enregistre** tout ce qu'ils ont préparé, en une seule fois, dans une seule transaction. |
| Le cas d'utilisation (`CreateItemCommandHandler`) | n'injecte **que** `IUnitOfWork`, et **décide quand** enregistrer : une fois, à la fin, quand toutes les règles métier sont passées. |

Le même exemple devient « tout ou rien » :

```csharp
unitOfWork.Orders.Add(order);
unitOfWork.Stock.Decrease(productId, 1);
await unitOfWork.SaveChangesAsync(ct); // les deux écritures réussissent ensemble, ou aucune
```

Un service n'a donc qu'une seule dépendance de persistance, quel que soit le nombre de dépôts qu'il utilise.

## Dans ce template

| Fichier | Couche | Rôle |
| --- | --- | --- |
| [IUnitOfWork.cs](../../src/Lab.Domain/Abstractions/IUnitOfWork.cs) | Domain, dossier `Abstractions/` | le port : ce dont le cas d'utilisation a besoin |
| [UnitOfWork.cs](../../src/Lab.Infrastructure/Persistence/UnitsOfWork/UnitOfWork.cs) | Infrastructure, dossier `Persistence/UnitsOfWork/` | l'implémentation EF Core |
| [CreateItemCommandHandler.cs](../../src/Lab.Application/Features/Items/Commands/CreateItem/CreateItemCommandHandler.cs) | Application | appelle `unitOfWork.Items.Add(item)` puis `unitOfWork.SaveChangesAsync()` |
| [DependencyInjection.cs](../../src/Lab.Infrastructure/DependencyInjection.cs) | Infrastructure | `services.AddScoped<IUnitOfWork, UnitOfWork>()` ; les dépôts ne sont plus enregistrés seuls |

## Ajouter un nouveau dépôt

Pour une nouvelle fonctionnalité, par exemple `Projects` :

1. Créez `IProjectRepository` dans `Domain/Projects/Repositories/` et `ProjectRepository` dans `Infrastructure/Persistence/Repositories/`, comme pour les éléments.
2. Ajoutez la propriété dans [IUnitOfWork.cs](../../src/Lab.Domain/Abstractions/IUnitOfWork.cs) : `IProjectRepository Projects { get; }`.
3. Implémentez-la dans [UnitOfWork.cs](../../src/Lab.Infrastructure/Persistence/UnitsOfWork/UnitOfWork.cs), sur le même modèle que `Items` :

   ```csharp
   private ProjectRepository? _projects;
   public IProjectRepository Projects => _projects ??= new ProjectRepository(db);
   ```

4. Dans le service, utilisez `unitOfWork.Projects`. N'injectez pas `IProjectRepository` directement.

Rien à ajouter dans `DependencyInjection.cs`. Si vous oubliez l'étape 2, le test `Chaque_depot_est_expose_par_le_unit_of_work` échoue ; si un service injecte un dépôt, c'est `Les_services_n_injectent_pas_les_depots_directement`.

`IUnitOfWork` est dans `Domain/Abstractions/` et non dans `Domain/Items/Repositories/` parce qu'il ne concerne pas une seule fonctionnalité : il est partagé par toutes. Les fonctionnalités suivantes (`Projects`, `Tickets`...) réutiliseront le même.

## Pourquoi c'est si court avec EF Core

Le `DbContext` d'EF Core **est déjà** un Unit of Work : son *change tracker* retient chaque entité ajoutée ou modifiée, et `SaveChanges` écrit tout dans une transaction. Notre classe `UnitOfWork` se contente donc de l'exposer derrière une interface.

Le point clé : `UnitOfWork` crée lui-même chaque dépôt avec **son** `AppDbContext`. Tous les dépôts partagent donc la même instance, et ce qu'ils ajoutent, le Unit of Work le voit et l'enregistre. L'`AppDbContext` et le Unit of Work sont enregistrés en **Scoped** : une instance par requête HTTP.

Pourquoi ne pas injecter directement `AppDbContext` dans `CreateItemCommandHandler` ? Parce que l'Application ne doit pas dépendre d'EF Core (le test `LayerDependencyTests` l'interdit). Avec l'interface, le cas d'utilisation reste testable avec un faux ([FakeUnitOfWork.cs](../../tests/Lab.UnitTests/Fakes/FakeUnitOfWork.cs)), sans base.

## Les transactions explicites

`SaveChangesAsync` suffit dans la plupart des cas. `ExecuteInTransactionAsync` sert quand un cas d'utilisation doit enregistrer **plusieurs fois** tout en restant « tout ou rien », par exemple pour récupérer un identifiant généré par la base avant de continuer :

```csharp
await unitOfWork.ExecuteInTransactionAsync(async ct =>
{
    unitOfWork.Orders.Add(order);
    await unitOfWork.SaveChangesAsync(ct);   // écrit, mais pas encore validé
    unitOfWork.Invoices.Add(Invoice.For(order));
}, cancellationToken);                       // enregistre le reste et valide (commit)
```

Si une exception est levée dans le bloc, la transaction est annulée (rollback) : la commande déjà écrite disparaît aussi.

## Ce que prouvent les tests

| Test | Ce qu'il prouve |
| --- | --- |
| [CreateItemCommandHandlerTests](../../tests/Lab.UnitTests/Application/Features/Items/Commands/CreateItem/CreateItemCommandHandlerTests.cs) | le cas d'utilisation enregistre une seule fois, et rien du tout si une règle métier échoue |
| [UnitOfWorkTests](../../tests/Lab.IntegrationTests/Persistence/UnitOfWorkTests.cs) | contre un vrai PostgreSQL : rien n'est écrit sans `SaveChangesAsync`, et une erreur dans une transaction annule tout |
| [UnitOfWorkConventionTests](../../tests/Lab.ArchitectureTests/Conventions/UnitOfWorkConventionTests.cs) | aucun dépôt n'expose `SaveChanges`, chaque dépôt est exposé par `IUnitOfWork`, aucun handler ni service n'injecte un dépôt directement |
| [FolderConventionTests](../../tests/Lab.ArchitectureTests/Conventions/FolderConventionTests.cs) | `UnitOfWork` est dans `UnitsOfWork/`, les ports du domaine dans `Repositories/` ou `Abstractions/` |

## Exercice

Ajoutez un endpoint `DELETE /items/{id}` : une méthode `Remove(Item item)` dans `IItemRepository`, un cas d'utilisation `DeleteAsync` qui appelle `unitOfWork.Items.Remove(item)` puis `unitOfWork.SaveChangesAsync()`. Écrivez d'abord le test unitaire avec `FakeUnitOfWork`.

## Pour aller plus loin

- [Unit of Work, Martin Fowler](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Le DbContext et sa durée de vie](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Transactions dans EF Core](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [Stratégies d'exécution et transactions](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency#execution-strategies-and-transactions)
