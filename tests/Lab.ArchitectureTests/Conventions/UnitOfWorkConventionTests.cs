using System.Reflection;
using Lab.Domain.Exceptions;

namespace Lab.ArchitectureTests.Conventions;

// Avec un Unit of Work, un dépôt prépare les modifications mais ne les enregistre jamais :
// seul IUnitOfWork expose SaveChangesAsync. Ce test empêche de remettre un SaveChanges dans un dépôt.
public sealed class UnitOfWorkConventionTests
{
    private static readonly Assembly Domain = typeof(DomainException).Assembly;

    [Fact]
    public void Les_depots_n_enregistrent_pas_eux_memes()
    {
        var offenders = Domain.GetTypes()
            .Where(type => type.IsInterface && type.Name.EndsWith("Repository", StringComparison.Ordinal))
            .Where(type => type.GetMethods().Any(method => method.Name.StartsWith("SaveChanges", StringComparison.Ordinal)))
            .Select(type => type.FullName)
            .ToList();

        offenders.ShouldBeEmpty("Ces dépôts exposent SaveChanges : passez par IUnitOfWork à la place.");
    }
}
