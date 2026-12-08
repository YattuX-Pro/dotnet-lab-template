# dotnet-lab-template

Socle commun des 12 labs du **Yattara .NET Engineering Lab** : une API .NET 10 en Clean Architecture, testée, conteneurisée et intégrée en continu, prête à devenir le lab de la semaine.

> Ce README sert aussi de modèle : dans chaque lab, gardez les 9 rubriques et remplacez leur contenu.

## 1. Pourquoi ce lab ?

Chaque lab du programme doit respecter la même Definition of Done. Ce template la remplit une fois pour toutes, pour que les 15 heures de la semaine aillent au sujet étudié et non à la plomberie. La décision est expliquée dans [ADR-0001](docs/adr/0001-socle-commun-des-labs.md).

## 2. Ce que vous allez apprendre

- Organiser une solution en couches Domain, Application, Infrastructure et Api, avec des dépendances orientées vers le domaine.
- Centraliser les versions NuGet (Central Package Management) et les réglages de build (`Directory.Build.props`).
- Renvoyer les erreurs métier au format ProblemDetails (RFC 9457).
- Tester à trois niveaux : domaine, architecture, intégration contre un vrai PostgreSQL.

## 3. Architecture

```
src/
├── Lab.Domain          entités, règles métier, ports (aucun package)
├── Lab.Application     cas d'utilisation, dépend du domaine seulement
├── Lab.Infrastructure  EF Core + PostgreSQL, implémente les ports
└── Lab.Api             Minimal APIs, ProblemDetails, OpenAPI, /health
tests/
├── Lab.UnitTests          domaine et cas d'utilisation, sans base
├── Lab.ArchitectureTests  règle de dépendance vérifiée par NetArchTest
└── Lab.IntegrationTests   API complète + PostgreSQL via Testcontainers
```

Le parcours complet d'une requête et le graphe des dépendances sont dans [docs/diagrams/architecture.md](docs/diagrams/architecture.md).

## 4. Démarrage rapide

Prérequis : [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) et Docker.

```bash
# Tout lancer (API + PostgreSQL) en une commande
docker compose -f deploy/docker-compose.yml up --build
# API sur http://localhost:8080, OpenAPI sur /openapi/v1.json, santé sur /health

# Ou en local : la base dans Docker, l'API avec dotnet
docker compose -f deploy/docker-compose.yml up -d db
dotnet run --project src/Lab.Api      # http://localhost:5080

# Build et tests (Docker requis pour les tests d'intégration)
dotnet build Lab.slnx
dotnet test --solution Lab.slnx
```

Des requêtes prêtes à l'emploi sont dans [src/Lab.Api/Lab.Api.http](src/Lab.Api/Lab.Api.http).

### Créer un nouveau lab depuis ce template

1. Sur GitHub, **Use this template** → `dotnet-<sujet>-lab`.
2. `./scripts/rename.sh TaskFlow` renomme la solution, les projets et les namespaces.
3. Remplacez l'entité d'exemple `Item` par le premier agrégat du lab, puis créez la première migration : `dotnet ef migrations add Initial -p src/TaskFlow.Infrastructure -s src/TaskFlow.Api`.
4. Mettez à jour ce README et écrivez l'ADR-0001 du lab.

## 5. Concepts expliqués pas à pas

| Concept | Où le voir |
| --- | --- |
| Entité qui protège ses règles | [Item.cs](src/Lab.Domain/Items/Item.cs) |
| Port déclaré dans le domaine | [IItemRepository.cs](src/Lab.Domain/Items/IItemRepository.cs) |
| Cas d'utilisation sans HTTP ni base | [ItemService.cs](src/Lab.Application/Items/ItemService.cs) |
| Adaptateur EF Core | [ItemRepository.cs](src/Lab.Infrastructure/Persistence/ItemRepository.cs) |
| Erreur métier → 400 ProblemDetails | [DomainExceptionHandler.cs](src/Lab.Api/Errors/DomainExceptionHandler.cs) |
| Composition root | [Program.cs](src/Lab.Api/Program.cs) |

Le guide détaillé se trouve dans [docs/guide](docs/guide/README.md).

## 6. Exercices

1. Ajoutez la règle « un titre ne peut pas commencer par un chiffre » en TDD, dans le domaine uniquement.
2. Remplacez `ItemRepository` par une implémentation en mémoire sans modifier Domain ni Application.
3. Ajoutez une référence de Lab.Domain vers EF Core et observez quel test échoue.
4. Ajoutez un endpoint `PUT /items/{id}` qui renomme un élément.

## 7. Tests

| Projet | Ce qu'il prouve | Base de données |
| --- | --- | --- |
| Lab.UnitTests | les règles métier et les cas d'utilisation | non |
| Lab.ArchitectureTests | la règle de dépendance entre couches | non |
| Lab.IntegrationTests | l'API de bout en bout : 201, 400 ProblemDetails, 404, /health | PostgreSQL réel (Testcontainers) |

La CI GitHub Actions lance le build, les tests et la couverture à chaque push, puis construit l'image Docker.

## 8. Décisions

- [ADR-0001 : un template commun pour les 12 labs](docs/adr/0001-socle-commun-des-labs.md)
- [Modèle d'ADR](docs/adr/0000-modele.md)

## 9. Pour aller plus loin

- [Architectures d'applications web courantes](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
- [Injection de dépendances dans ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0)
- [Gestion des erreurs et ProblemDetails](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0)
- [Tests d'intégration ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests?view=aspnetcore-10.0)
- [Central Package Management](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management)
- [Testcontainers for .NET](https://dotnet.testcontainers.org/)

---

Conventions : [Conventional Commits](https://www.conventionalcommits.org/fr/), versions SemVer (`v1.0.0` à la publication), licence [MIT](LICENSE). Aucun secret n'est versionné : les identifiants de `deploy/docker-compose.yml` et `appsettings.Development.json` ne servent qu'en local.
