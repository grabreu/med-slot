using Mediator;
using MedSlot.Monitoring.Contracts.Events;
using Microsoft.Extensions.Logging;

namespace MedSlot.Telegram.Integrations;

public sealed partial class SendOpeningAlertHandler(ILogger<SendOpeningAlertHandler> logger)
    : INotificationHandler<OpeningFoundEvent>
{
    public ValueTask Handle(OpeningFoundEvent notification, CancellationToken cancellationToken)
    {
        LogOpeningFound(notification.SubscriberId);

        return ValueTask.CompletedTask;
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Opening found for {SubscriberId}")]
    private partial void LogOpeningFound(Guid subscriberId);
}

