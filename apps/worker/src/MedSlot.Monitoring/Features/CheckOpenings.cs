using Desfecho;
using Mediator;
using MedSlot.Monitoring.Contracts.Events;
using MedSlot.Monitoring.Schedule;
using MedSlot.Monitoring.SentAlerts;
using MedSlot.Monitoring.Subscribers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MedSlot.Monitoring.Features;

public sealed record CheckOpeningsCommand : ICommand<Result>;

public sealed partial class CheckOpeningsHandler(
    IOptions<List<Subscriber>> subscribers,
    ISusSchedule schedule,
    ISentAlertStore sentAlerts,
    IPublisher publisher,
    ILogger<CheckOpeningsHandler> logger) : ICommandHandler<CheckOpeningsCommand, Result>
{
    public async ValueTask<Result> Handle(CheckOpeningsCommand command, CancellationToken cancellationToken)
    {
        var activeSubscribers = subscribers.Value.Where(subscriber => subscriber.IsActive).ToList();

        LogActiveSubscribersFound(activeSubscribers.Count);

        var alerted = 0;
        var failed = 0;

        foreach (var subscriber in activeSubscribers)
        {
            try
            {
                var hasOpening = await schedule.HasOpeningAsync(subscriber.Cpf, subscriber.BirthDate, cancellationToken);
                var wasSent = await sentAlerts.WasSentAsync(subscriber.Id, cancellationToken);

                if (hasOpening && !wasSent)
                {
                    await publisher.Publish(new OpeningFoundEvent(subscriber.Id, subscriber.TelegramChatId), cancellationToken);
                    await sentAlerts.MarkAsSentAsync(subscriber.Id, cancellationToken);
                    alerted++;
                }
                else if (!hasOpening && wasSent)
                {
                    await sentAlerts.ClearAsync(subscriber.Id, cancellationToken);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogCheckFailed(exception, subscriber.Id);
                failed++;
            }
        }

        LogCheckFinished(activeSubscribers.Count, alerted, failed);

        if (failed > 0)
        {
            return Result.Failure($"{failed} subscriber(s) failed.");
        }

        return Result.Success();
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Found {Count} active subscribers")]
    private partial void LogActiveSubscribersFound(int count);

    [LoggerMessage(Level = LogLevel.Information, Message = "Checked {Checked} subscribers: {Alerted} alerted, {Failed} failed")]
    private partial void LogCheckFinished(int @checked, int alerted, int failed);

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to check {SubscriberId}")]
    private partial void LogCheckFailed(Exception exception, Guid subscriberId);
}
