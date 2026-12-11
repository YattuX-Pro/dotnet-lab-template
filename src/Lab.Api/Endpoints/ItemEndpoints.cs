using Lab.Application.Items.Dtos;
using Lab.Application.Items.Interfaces;

namespace Lab.Api.Endpoints;

internal static class ItemEndpoints
{
    public static IEndpointRouteBuilder MapItemEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/items").WithTags("Items");

        group.MapPost("/", async (CreateItemCommand command, IItemService service, CancellationToken cancellationToken) =>
        {
            var item = await service.CreateAsync(command, cancellationToken);
            return TypedResults.Created($"/items/{item.Id}", item);
        });

        group.MapGet("/{id:guid}", async Task<IResult> (Guid id, IItemService service, CancellationToken cancellationToken) =>
        {
            var item = await service.GetAsync(id, cancellationToken);
            return item is null ? TypedResults.NotFound() : TypedResults.Ok(item);
        });

        return app;
    }
}
