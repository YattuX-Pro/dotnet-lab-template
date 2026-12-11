namespace Lab.Domain.Abstractions;

/// <summary>
/// Unit of Work : regroupe toutes les modifications d'un cas d'utilisation et les enregistre
/// en une seule fois. Les dépôts ajoutent, modifient ou suppriment en mémoire ; seul le
/// cas d'utilisation décide quand tout part en base, en appelant <see cref="SaveChangesAsync"/>.
/// Port commun à toutes les fonctionnalités, implémenté dans Infrastructure.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Enregistre en base, en une seule transaction, tout ce que les dépôts ont préparé.
    /// Renvoie le nombre de lignes écrites.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Exécute <paramref name="operation"/> dans une transaction explicite, puis enregistre et valide.
    /// Si l'opération lève une exception, rien n'est écrit (rollback). Utile quand un cas
    /// d'utilisation doit appeler <see cref="SaveChangesAsync"/> plusieurs fois, par exemple pour
    /// obtenir une valeur générée par la base, tout en restant « tout ou rien ».
    /// </summary>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken);
}
