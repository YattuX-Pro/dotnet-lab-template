using Lab.Application;
using Mapster;

namespace Lab.UnitTests.Application.Mappings;

// Vérifie toutes les configurations Mapster d'un coup : une propriété du DTO
// sans source dans l'entité fait échouer ce test au lieu de partir vide en production.
public sealed class MappingConfigTests
{
    [Fact]
    public void Toutes_les_configurations_Mapster_sont_valides()
    {
        var config = new TypeAdapterConfig { RequireDestinationMemberSource = true };
        config.Scan(typeof(DependencyInjection).Assembly);

        Should.NotThrow(() => config.Compile());
    }
}
