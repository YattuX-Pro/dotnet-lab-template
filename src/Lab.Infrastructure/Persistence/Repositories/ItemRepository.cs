using Lab.Domain.Items.Entities;
using Lab.Domain.Items.Repositories;
using Lab.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Lab.Infrastructure.Persistence.Repositories;

internal sealed class ItemRepository(AppDbContext db) : IItemRepository
{
    public Task<Item?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Items.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public void Add(Item item) => db.Items.Add(item);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
