using Desfecho;
using Mediator;
using MedSlot.Monitoring.Contracts.Events;
using MedSlot.Monitoring.Schedule;
using MedSlot.Monitoring.Subscribers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MedSlot.Monitoring.Features;

public sealed record CheckOpeningsCommand : ICommand<Result>;

public sealed partial class CheckOpeningsHandler(
    IOptions<List<Subscriber>> subscribers,
    ISusSchedule schedule,
    IPublisher publisher,
    ILogger<CheckOpeningsHandler> logger) : ICommandHandler<CheckOpeningsCommand, Result>
{
    public async ValueTask<Result> Handle(CheckOpeningsCommand command, CancellationToken cancellationToken)
    {
        var activeSubscribers = subscribers.Value.Where(subscriber => subscriber.IsActive).ToList();

        LogActiveSubscribersFound(activeSubscribers.Count);

        var failed = 0;

        foreach (var subscriber in activeSubscribers)
        {
            try
            {
                if (await schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, cancellationToken))
                {
                    await publisher.Publish(new OpeningFoundEvent(subscriber.Id, subscriber.TelegramChatId), cancellationToken);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogCheckFailed(exception, subscriber.Id);
                failed++;
            }
        }

        if (failed > 0)
        {
            return Result.Failure($"{failed} subscriber(s) failed.");
        }

        return Result.Success();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Found {Count} active subscribers")]
    private partial void LogActiveSubscribersFound(int count);

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to check {SubscriberId}")]
    private partial void LogCheckFailed(Exception exception, Guid subscriberId);
}
