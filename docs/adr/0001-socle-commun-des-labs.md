# ADR-0001 : Un template commun pour les 12 labs

- **Statut** : accepté
- **Date** : 2026-12-08

## Contexte

Le programme prévoit 12 repositories en 12 semaines, à 15 heures par semaine. Chacun doit respecter la même Definition of Done : .NET 10, Nullable, avertissements en erreur, Central Package Management, tests unitaires et Testcontainers, CI GitHub Actions, `docker compose up`, README pédagogique et ADR. Refaire ce socle à la main coûterait 2 à 3 heures par lab.

## Options envisagées

1. **Repartir de `dotnet new` à chaque lab** : aucune préparation, mais 25 à 35 heures perdues sur le programme et des écarts entre les repos.
2. **Un template `dotnet new` publié sur NuGet** : très souple, mais il faut maintenir un package en plus des labs.
3. **Un repository GitHub marqué comme template** : un clic pour créer un lab, puis `scripts/rename.sh` pour le nommer.

## Décision

Option 3. C'est la plus simple à maintenir, et chaque lab garde un historique propre dès son premier commit.

## Conséquences

- Chaque lab démarre avec un build vert, des tests et une CI en quelques minutes.
- Le schéma est créé par `EnsureCreated` en développement, pour que la démo marche sans migration. Chaque lab remplace cet appel par sa première migration EF Core (`dotnet ef migrations add Initial`) dès que son modèle est posé.
- L'entité `Item` n'est qu'un exemple : elle est supprimée ou renommée dans chaque lab.
- Une amélioration du socle doit être reportée à la main dans les labs déjà créés.
