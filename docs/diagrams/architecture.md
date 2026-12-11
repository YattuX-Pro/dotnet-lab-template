# Architecture

## Dépendances entre projets

Les flèches pointent vers ce dont un projet dépend. Tout converge vers le domaine.

```mermaid
flowchart LR
    Api[Lab.Api<br/>Minimal APIs, ProblemDetails, OpenAPI] --> Application
    Api --> Infrastructure
    Infrastructure[Lab.Infrastructure<br/>EF Core, PostgreSQL] --> Application
    Application[Lab.Application<br/>cas d'utilisation] --> Domain
    Infrastructure -. implémente IItemRepository et IUnitOfWork .-> Domain
    Domain[Lab.Domain<br/>entités, règles, ports]
```

## Parcours d'une requête POST /items

```mermaid
sequenceDiagram
    participant C as Client
    participant E as ItemEndpoints (Api)
    participant S as ItemService (Application)
    participant D as Item (Domain)
    participant U as UnitOfWork (Infrastructure)
    participant R as ItemRepository (Infrastructure)
    participant P as PostgreSQL
    C->>E: POST /items { title }
    E->>S: CreateAsync(command)
    S->>D: Item.Create(title, now)
    alt titre invalide
        D-->>E: DomainException
        E-->>C: 400 application/problem+json
    else titre valide
        S->>U: Items
        U-->>S: ItemRepository (même DbContext)
        S->>R: Add(item) : préparé en mémoire
        S->>U: SaveChangesAsync()
        U->>P: INSERT INTO items (une transaction)
        S-->>E: ItemResponse
        E-->>C: 201 Created + Location
    end
```
