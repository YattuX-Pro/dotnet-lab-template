using Lab.Application.Items.Dtos;
using Lab.Domain.Items.Entities;
using Mapster;

namespace Lab.Application.Items.Mappings;

/// <summary>
/// Configuration Mapster des éléments, chargée automatiquement par AddApplication().
/// Item et ItemResponse ont les mêmes noms de propriétés : Mapster les associe tout seul.
/// Déclarer la paire ici permet au test MappingConfigTests de la valider.
/// Quand un nom diffère, précisez-le, par exemple :
///     .Map(dest => dest.Label, src => src.Title);
/// </summary>
public sealed class ItemMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Item, ItemResponse>();
    }
}
