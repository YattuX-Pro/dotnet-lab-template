using Lab.Application.Items.Dtos;
using Lab.Domain.Items.Entities;

namespace Lab.Application.Items.Mappings;

/// <summary>
/// Conversions entre l'entité du domaine et les DTO de l'application.
/// </summary>
public static class ItemMappings
{
    public static ItemResponse ToResponse(this Item item) => new(item.Id, item.Title, item.CreatedAt);
}
