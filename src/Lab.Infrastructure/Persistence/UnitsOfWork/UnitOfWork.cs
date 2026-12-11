using Lab.Domain.Abstractions;
using Lab.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Lab.Infrastructure.Persistence.UnitsOfWork;

/// <summary>
/// Implémentation EF Core du Unit of Work. Le DbContext suit déjà toutes les modifications
/// (change tracker) : il suffit de partager la même instance, enregistrée en Scoped, entre
/// les dépôts et cette classe pour que tout ce qu'ils préparent parte en un seul SaveChanges.
/// </summary>
internal sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken)
    {
        // Déjà dans une transaction : on s'y joint, c'est l'appelant qui validera.
        if (db.Database.CurrentTransaction is not null)
        {
            await operation(cancellationToken);
            return;
        }

        // La stratégie d'exécution d'EF Core rejoue tout le bloc si la connexion tombe
        // (quand une stratégie de reconnexion est activée) : la transaction doit donc être ouverte dedans.
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            async token =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync(token);
                try
                {
                    await operation(token);
                    await db.SaveChangesAsync(token);
                    await transaction.CommitAsync(token);
                }
                catch
                {
                    // Sans Commit, la transaction est annulée à sa libération (rollback).
                    // On oublie aussi les modifications en mémoire pour ne pas les réenregistrer plus tard.
                    db.ChangeTracker.Clear();
                    throw;
                }
            },
            cancellationToken);
    }
}
