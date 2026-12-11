using Lab.Application.Messaging.Interfaces;
using Lab.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Lab.Application.Behaviors;

/// <summary>
/// Journalise chaque message envoyé à l'Application : son nom, sa durée et son éventuelle erreur.
/// Les handlers n'écrivent aucune ligne de log : ce comportement s'en charge pour tous.
/// </summary>
/// <remarks>
/// Une règle métier non respectée (<see cref="DomainException"/>) est une erreur du client (400) :
/// on la note en avertissement. Toute autre exception est une vraie panne : on la note en erreur.
/// Dans les deux cas l'exception continue son chemin (l'API la transforme en réponse HTTP).
/// </remarks>
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger,
    TimeProvider clock) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> HandleAsync(TRequest request, Func<Task<TResponse>> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        var requestName = typeof(TRequest).Name;
        var start = clock.GetTimestamp();
        logger.LogInformation("Début de {RequestName}", requestName);

        try
        {
            var response = await next();
            logger.LogInformation(
                "Fin de {RequestName} en {ElapsedMilliseconds} ms",
                requestName,
                clock.GetElapsedTime(start).TotalMilliseconds);
            return response;
        }
        catch (DomainException exception)
        {
            logger.LogWarning(
                exception,
                "Règle métier non respectée dans {RequestName} après {ElapsedMilliseconds} ms : {Reason}",
                requestName,
                clock.GetElapsedTime(start).TotalMilliseconds,
                exception.Message);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Échec de {RequestName} après {ElapsedMilliseconds} ms",
                requestName,
                clock.GetElapsedTime(start).TotalMilliseconds);
            throw;
        }
    }
}
