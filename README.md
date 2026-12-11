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

**Option 1, recommandée : le package NuGet `Yatt.Templates`.** Pas besoin de passer par GitHub ni par un script de renommage.

```bash
dotnet new install Yatt.Templates        # une seule fois par machine
dotnet new yatt-clean -o TaskFlow        # crée le dossier TaskFlow avec TaskFlow.slnx, src/TaskFlow.Api, etc.
cd TaskFlow
dotnet build TaskFlow.slnx && dotnet test --solution TaskFlow.slnx
```

Le nom passé à `-o` (ou `-n`) remplace le préfixe `Lab.` partout : solution, projets, dossiers et namespaces. `dotnet new update` récupère la dernière version publiée du template.

**Option 2 : le bouton GitHub.** **Use this template** → `dotnet-<sujet>-lab`, puis `./scripts/rename.sh TaskFlow`.

Ensuite, dans les deux cas :

1. Remplacez l'entité d'exemple `Item` par le premier agrégat du lab, puis créez la première migration : `dotnet ef migrations add Initial -p src/TaskFlow.Infrastructure -s src/TaskFlow.Api`.
2. Mettez à jour ce README et écrivez l'ADR-0001 du lab.

### Faire évoluer et publier le template

Le dépôt du template contient deux fichiers en plus, qui ne sont pas copiés dans les projets générés :

- `.template.config/template.json` décrit le template pour `dotnet new` (nom court `yatt-clean`, remplacement de `Lab.`) ;
- `pack/Yatt.Templates.csproj` emballe tout le dépôt dans le package NuGet `Yatt.Templates`.

Le package peut contenir plusieurs templates. Pour en ajouter un (par exemple `yatt-modulith` ou `yatt-microservices`), créez un dossier `templates/<nom court>/` avec son propre `.template.config/template.json` (un `shortName` et une `identity` différents) : il est emballé automatiquement dans le même package, à côté de `yatt-clean`.

Tester une modification en local, sans rien publier :

```bash
dotnet pack pack/Yatt.Templates.csproj -c Release -o artifacts
dotnet new uninstall Yatt.Templates                       # retire la version déjà installée, s'il y en a une
dotnet new install artifacts/Yatt.Templates.1.0.0.nupkg
dotnet new yatt-clean -o /tmp/Essai
```

Publier une nouvelle version : poussez un tag SemVer, par exemple `git tag v1.1.0 && git push origin v1.1.0`. Le workflow [Package NuGet](.github/workflows/template-package.yml) construit le package avec la version du tag, génère un projet de test, le compile, lance ses tests, puis l'envoie sur nuget.org avec le secret `NUGET_API_KEY`.

## 5. Concepts expliqués pas à pas

| Concept | Où le voir |
| --- | --- |
| Entité qui protège ses règles | [Item.cs](src/Lab.Domain/Items/Item.cs) |
| Port déclaré dans le domaine | [IItemRepository.cs](src/Lab.Domain/Items/IItemRepository.cs) |
| Cas d'utilisation sans HTTP ni base | [ItemService.cs](src/Lab.Application/Items/ItemService.cs) |
| Interface injectée dans l'API | [IItemService.cs](src/Lab.Application/Items/IItemService.cs) |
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

La CI GitHub Actions lance le build, les tests et la couverture à chaque push, puis construit l'image Docker. Dans le dépôt du template, un second workflow vérifie aussi que le package NuGet s'installe et génère un projet qui compile.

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
