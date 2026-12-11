# Yatt.Templates

Template `dotnet new` d'une API .NET 10 en Clean Architecture, prête à l'emploi :

- couches **Domain**, **Application**, **Infrastructure** (EF Core + PostgreSQL) et **Api** (Minimal APIs, ProblemDetails, OpenAPI, `/health`) ;
- tests unitaires, tests d'architecture (NetArchTest) et tests d'intégration (Testcontainers) ;
- Central Package Management, Dockerfile, `docker compose` et CI GitHub Actions.

## Installation

```bash
dotnet new install Yatt.Templates
```

## Créer un projet

```bash
dotnet new yatt-clean -o TaskFlow
cd TaskFlow
dotnet build TaskFlow.slnx
dotnet test --solution TaskFlow.slnx
```

Le nom donné à `-o` (ou à `-n`) remplace `Lab` partout : solution, projets, dossiers et namespaces.

## Templates inclus

| Commande | Contenu |
| --- | --- |
| `dotnet new yatt-clean -o TaskFlow` | API .NET 10 en Clean Architecture |

D'autres templates (modulith, microservices) rejoindront ce même package.

## Mise à jour et désinstallation

```bash
dotnet new update                      # passe à la dernière version publiée
dotnet new uninstall Yatt.Templates
```

Code source : https://github.com/YattuX-Pro/dotnet-lab-template
